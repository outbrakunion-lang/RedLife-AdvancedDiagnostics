using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using RedLife.Shared;
using UnityEngine;
using System.Text.Json;
using System.Globalization;
using NWH.VehiclePhysics2;

namespace RedLife.AdvancedDiagnostics;

[BepInPlugin(Id, "Red Life Advanced Diagnostics", "0.2.5")]
public sealed class Plugin : BasePlugin
{
    public const string Id="local.redlife.advanceddiagnostics";
    internal static ManualLogSource Logger;
    internal static ConfigEntry<string> Language;
    internal static ConfigEntry<float> Range;
    internal static ConfigEntry<KeyCode> Toggle, Rescan, Export, SwitchLanguage;
    private DiagnosticsPanel panel;
    public override void Load()
    {
        Logger=Log;Language=Config.Bind("UI","Language","auto");
        Range=Config.Bind("Diagnostics","RangeMetres",8f,new ConfigDescription("Maximum distance for selection and scan",new AcceptableValueRange<float>(2,30)));
        Toggle=Config.Bind("UI","ToggleKey",KeyCode.F7,"Ctrl + key");
        Rescan=Config.Bind("UI","ScanKey",KeyCode.F12,"Ctrl + key");
        Export=Config.Bind("UI","ExportKey",KeyCode.End,"Ctrl + key; writes report only, never save data");
        SwitchLanguage=Config.Bind("UI","LanguageKey",KeyCode.F8,"Ctrl + key; switch between Russian and English");
        panel=AddComponent<DiagnosticsPanel>();Log.LogInfo("Advanced Diagnostics: Ctrl+F7, Ctrl+F8 language, Ctrl+F12 rescan, Ctrl+End export.");
    }
    public override bool Unload(){if(panel!=null){panel.enabled=false;UnityEngine.Object.Destroy(panel);}return true;}
}
internal enum Severity { Critical, Warning, Unknown, Info }
internal sealed class Finding
{
    public string Category {get;set;}
    public string Name {get;set;}
    public string Value {get;set;}
    public string Advice {get;set;}
    public string Status {get;set;}
    public string Source {get;set;}
    [System.Text.Json.Serialization.JsonIgnore] internal Severity Level;
    [System.Text.Json.Serialization.JsonIgnore] internal Transform Target;
}
internal sealed class Report
{
    public DateTime CapturedUtc {get;set;}=DateTime.UtcNow;
    public string Vehicle {get;set;}
    public string Scene {get;set;}
    public string Language {get;set;}
    public string UnitNote {get;set;}="Raw values are native game values; no guessed percentages or units.";
    public List<Finding> Findings {get;set;}=new();
}
internal sealed class Scanner
{
    private readonly string lang;
    private readonly Report report;
    private readonly VehicleCondition car;
    private readonly HashSet<int> seenBolts=new();
    private readonly Dictionary<CarSystem,bool> modelled=new();
    private int loggedErrors;
    internal Scanner(VehicleCondition v,string language)
    {
        car=v;lang=language;report=new Report{Vehicle=v.gameObject.name,Scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name,Language=Ui.Russian(lang)?"ru":"en"};
    }
    private string T(string ru,string en)=>Ui.T(lang,ru,en);
    private void Add(string group,string name,string value,Severity severity,string source,string advice="",Transform target=null)
    {report.Findings.Add(new Finding{Category=group,Name=name,Value=value,Level=severity,Status=severity.ToString(),Source=source,Advice=advice,Target=target});}
    private void Guard(string group,string source,Action action)
    {try{action();}catch(Exception ex){Add(group,T("Данные недоступны","Data unavailable"),ex.GetType().Name,Severity.Unknown,source);if(loggedErrors++<20)Plugin.Logger.LogWarning($"{source}: {ex.Message}");}}
    private void Flag(string group,string name,Func<bool> get,string source,string advice,bool critical=false)
    {Guard(group,source,()=>{if(get())Add(group,name,T("Обнаружено","Detected"),critical?Severity.Critical:Severity.Warning,source,advice,car.transform);});}
    private void Number(string group,string name,Func<float> get,string source,string unit=" raw")
    {Guard(group,source,()=>{float f=get();Add(group,name,Ui.Num(f)+(float.IsFinite(f)?unit:""),float.IsFinite(f)?Severity.Info:Severity.Unknown,source);});}
    private void Leak(string group,LeakFluid fluid)=>Guard(group,"VehicleCondition.LeakRate",()=>{
        float rate=car.LeakRate(fluid);
        if(!float.IsFinite(rate)||rate<0)Add(group,T("Утечка: ","Leak: ")+fluid,"N/A",Severity.Unknown,"VehicleCondition.LeakRate");
        else if(rate>0)Add(group,T("Утечка: ","Leak: ")+fluid,Ui.Num(rate)+" raw",Severity.Warning,"VehicleCondition.LeakRate",T("Найди источник утечки.","Locate leak source."));
    });
    private bool Modelled(CarSystem system,string group)
    {
        if(modelled.TryGetValue(system,out bool value))return value;
        try { value=car.IsModelled(system); modelled[system]=value; if(!value)Add(group,system.ToString(),T("Система не моделируется","System not modelled"),Severity.Unknown,"VehicleCondition.IsModelled"); return value; }
        catch(Exception ex){modelled[system]=false;Add(group,system.ToString(),T("Поддержка неизвестна","Support unknown"),Severity.Unknown,"VehicleCondition.IsModelled");if(loggedErrors++<20)Plugin.Logger.LogWarning(ex.Message);return false;}
    }
    private void MechanicScan()
    {
        const string source="MechanicCar.Snapshot";
        string group=T("Осмотр механика","Mechanic inspection");
        Guard(group,source,()=>
        {
            var vehicle=car.Vehicle;
            if(vehicle==null){Add(group,T("Осмотр недоступен","Inspection unavailable"),"N/A",Severity.Unknown,source);return;}
            var s=MechanicCar.Snapshot(vehicle);
            if(s==null){Add(group,T("Осмотр недоступен","Inspection unavailable"),"N/A",Severity.Unknown,source);return;}
            void Problem(string ru,string en,bool present,bool critical=false)
            {if(present)Add(group,T(ru,en),T("Обнаружено","Detected"),critical?Severity.Critical:Severity.Warning,source);}
            void Raw(string ru,string en,float value)
            {Add(group,T(ru,en),Ui.Num(value)+(float.IsFinite(value)?" raw":""),float.IsFinite(value)?Severity.Info:Severity.Unknown,source);}
            Problem("Нет охлаждающей жидкости","Coolant absent",Modelled(CarSystem.Cooling,group)&&!s.hasCoolant);
            Problem("Нет масла","Oil absent",car.OilCounts&&!s.hasOil,true);
            Problem("Нет аккумулятора","Battery absent",car.needsBattery&&!s.hasBattery);
            Add(group,T("Карбюратор найден","Carburetor present"),s.hasCarburetor.ToString(),Severity.Info,source);
            Problem("Нет топливного бака","Fuel tank absent",s.realParts&&Modelled(CarSystem.Engine,group)&&!s.hasFuelTank,true);
            // Snapshot.hasRadiator is not reliable for every vehicle variant. A visible
            // radiator was reported absent in build 27390923; do not call it a fault.
            Problem("Запуск двигателя заблокирован","Engine start blocked",s.startBlocked,true);
            Problem("Не крутит стартер","Starter cannot crank",s.startTried==StartOutcome.NoCrank);
            Add(group,T("Стартер может крутить","Starter can crank"),s.canCrank.ToString(),Severity.Info,source);
            Problem("Течь радиатора","Radiator leak",s.radiatorLeak);
            Problem("Течь масляного поддона","Oil sump leak",s.sumpLeak);
            Problem("Ослаблена сливная пробка","Drain plug loose",s.drainPlugLoose);
            if(s.hasTiming)Raw("Угол зажигания","Ignition timing",s.timingDeg);
            Problem("Неверное топливо обнаружено","Wrong fuel noticed",s.fuelWrongNoticed,true);
            Problem("Треснуло лобовое стекло","Windscreen cracked",s.windscreenCracked);
            if(s.rearGlassGone>0)Add(group,T("Нет задних стёкол","Rear glass missing"),s.rearGlassGone.ToString(CultureInfo.InvariantCulture),Severity.Warning,source);
            if(s.sideGlassGone>0)Add(group,T("Нет боковых стёкол","Side glass missing"),s.sideGlassGone.ToString(CultureInfo.InvariantCulture),Severity.Warning,source);
            var start=s.startTried;
            Add(group,T("Последняя попытка запуска","Last start attempt"),start.ToString(),
                start==StartOutcome.NoCrank||start==StartOutcome.NoFuel||start==StartOutcome.WontStart?Severity.Warning:Severity.Info,source);
            Add(group,T("Двигатель способен запуститься","Engine start available"),s.hasEngineStart.ToString(),Severity.Info,source);
            Add(group,T("Реальные детали моделируются","Physical parts modelled"),s.realParts.ToString(),Severity.Info,source);
            Add(group,T("Дизельное топливо","Diesel fuel"),s.fuelDiesel.ToString(),Severity.Info,source);
            Add(group,T("Смешанная охлаждающая жидкость","Mixed coolant"),s.coolantMix.ToString(),Severity.Info,source);
            Add(group,T("Положение винта карбюратора","Carburetor screw stage"),s.carbStage.ToString(CultureInfo.InvariantCulture)+" raw",Severity.Info,source);
            Raw("Уровень охлаждения","Coolant level",s.coolantLevel);
            Raw("Чистота охлаждения","Coolant purity",s.coolantPurity);
            Raw("Уровень масла","Oil level",s.oilLevel);
            Raw("Чистота масла","Oil purity",s.oilPurity);
            Raw("Заряд аккумулятора","Battery charge",s.batteryCharge);
            Raw("Топливо","Fuel",s.fuel);
            Raw("Неправильное топливо","Wrong fuel",s.fuelWrong);
            Raw("Смесь: гликоль","Mixture: glycol",s.coolantGlycol);
            Raw("Смесь: моча","Mixture: urine",s.coolantUrine);
            Raw("Смесь: спирт","Mixture: alcohol",s.coolantAlcohol);
            Raw("Разрегулировка","Misalignment",s.misalignment);
            Raw("Прокладка ГБЦ","Head gasket",s.headGasket);
            Raw("Поршни","Pistons",s.pistons);
            Raw("Крепление двигателя","Engine mount",s.mount);
            Raw("Радиатор","Radiator",s.radiator);
            Raw("Пропуски зажигания","Misfire",s.misfire);
            var parts=s.parts;
            if(parts!=null)
            {
                int count=Math.Min(parts.Count,512);
                for(int i=0;i<count;i++)Guard(group,$"{source}.parts[{i}]",()=>
                {
                    var p=parts[i];if(p==null)return;
                    string name=FriendlyPart(string.IsNullOrWhiteSpace(p.name)?p.nameKey:p.name);
                    if(string.IsNullOrWhiteSpace(name))name=T("Деталь","Part")+" "+i;
                    if(p.missing)Add(group,name,T("Отсутствует","Missing"),p.blocksStart?Severity.Critical:Severity.Warning,source+".parts",T("Проверь место установки.","Inspect mounting point."));
                    if(p.worn)Add(group,name,T("Изношена","Worn"),Severity.Warning,source+".parts",T("Проверь или замени деталь.","Inspect or replace part."));
                });
                if(parts.Count>count)Add(group,T("Список деталей неполный","Part list truncated"),$"{count}/{parts.Count}",Severity.Unknown,source+".parts");
            }
            var missing=s.missingWheels;
            if(missing!=null)for(int i=0;i<Math.Min(missing.Count,32);i++)Add(group,T("Отсутствует колесо","Wheel missing"),missing[i],Severity.Warning,source+".missingWheels");
            var leaks=s.looseLeaks;
            if(leaks!=null)for(int i=0;i<Math.Min(leaks.Count,64);i++)
            {
                var leak=leaks[i];if(leak==null)continue;
                Add(group,T("Ослабленное соединение с утечкой","Loose connection with leak"),leak.name??leak.nameKey??"?",Severity.Warning,source+".looseLeaks");
            }
            var loose=s.notTight;
            if(loose!=null)
            {
                int count=Math.Min(loose.Count,256);
                for(int i=0;i<count;i++)Guard(group,$"{source}.notTight[{i}]",()=>
                {
                    var fact=loose[i];if(fact==null)return;
                    Add(group,T("Незатянутый крепёж","Loose fastener"),fact.name??fact.nameKey??"?",Severity.Warning,source+".notTight");
                });
                if(loose.Count>count)Add(group,T("Список крепежа неполный","Fastener list truncated"),$"{count}/{loose.Count}",Severity.Unknown,source+".notTight");
            }
            var doors=s.tornDoors;
            if(doors!=null)for(int i=0;i<Math.Min(doors.Count,32);i++)
            {
                var door=doors[i];if(door==null)continue;
                Add(group,T("Повреждённая дверь","Damaged door"),door.name??door.key??"?",Severity.Warning,source+".tornDoors");
            }
            var tyreFacts=s.tyres;
            if(tyreFacts!=null)for(int i=0;i<Math.Min(tyreFacts.Count,32);i++)
            {
                var tyre=tyreFacts[i];if(tyre==null)continue;
                Add(group,T("Износ шины","Tyre wear")+" "+(tyre.position??i.ToString(CultureInfo.InvariantCulture)),Ui.Num(tyre.wear)+" raw",float.IsFinite(tyre.wear)?Severity.Info:Severity.Unknown,source+".tyres");
            }
        });
    }
    private string FriendlyPart(string raw)
    {
        if(string.IsNullOrWhiteSpace(raw))return raw;
        string key=raw.StartsWith("Vehicle.Part.",StringComparison.Ordinal)?raw.Substring("Vehicle.Part.".Length):raw;
        if(key=="NumberPlate")return T("Номерной знак","Number plate");
        if(key=="HeadGasket")return T("Прокладка ГБЦ","Head gasket");
        if(key=="Radiator")return T("Радиатор","Radiator");
        key=System.Text.RegularExpressions.Regex.Replace(key,@"([a-z0-9])([A-Z])","$1 $2").Replace('_',' ').Replace('.',' ');
        return key;
    }
    private void BodyScan()
    {
        string group=T("Кузов","Body");
        Guard(group,"CarDamage.parts",()=>
        {
            var vehicle=car.Vehicle;
            if(vehicle==null)return;
            var damage=vehicle.GetComponent<CarDamage>();
            if(damage==null)damage=vehicle.GetComponentInChildren<CarDamage>();
            if(damage==null)return;
            var meshes=damage.parts;
            if(meshes==null)return;
            int count=Math.Min(meshes.Count,256);
            for(int i=0;i<count;i++)Guard(group,$"CarDamage.parts[{i}]",()=>
            {
                var mesh=meshes[i];if(mesh==null)return;
                float depth=mesh.MaxDepth;
                int vertices=mesh.DentedVertices;
                if((float.IsFinite(depth)&&depth>0f) || vertices>0)
                    Add(group,mesh.PartId??T("Кузовная деталь","Body part"),$"{T("Глубина","Depth")} {Ui.Num(depth)} raw; {T("вершин","vertices")} {vertices}",Severity.Warning,"CarDamageMesh.MaxDepth / DentedVertices");
            });
            if(meshes.Count>count)Add(group,T("Сканирование кузова неполное","Body scan truncated"),$"{count}/{meshes.Count}",Severity.Unknown,"CarDamage.parts");
        });
    }
    internal Report Scan()
    {
        string engine=T("Двигатель","Engine"),elec=T("Электрика","Electrical"),brakes=T("Тормоза","Brakes"),trans=T("Трансмиссия","Transmission"),parts=T("Детали","Parts"),tyres=T("Шины","Tyres"),health=T("Состояние систем","System health");
        if(Modelled(CarSystem.Engine,engine))
        {
            Guard(engine,"VehicleCondition.EngineRunningNow",()=>Add(engine,T("Двигатель","Engine"),car.EngineRunningNow?T("Работает","Running"):T("Остановлен","Stopped"),Severity.Info,"VehicleCondition.EngineRunningNow"));
            Number(engine,T("Температура","Temperature"),()=>car.EngineTemperatureNow,"VehicleCondition.EngineTemperatureNow"," raw");
            Flag(engine,T("Топливный бак пуст","Tank dry"),()=>car.TankDry,"VehicleCondition.TankDry",T("Проверь уровень топлива.","Check fuel level."),true);
            Flag(engine,T("Недостаточная подача топлива","Fuel starved"),()=>car.FuelStarved,"VehicleCondition.FuelStarved",T("Проверь топливную систему.","Inspect fuel system."));
            Guard(engine,"VehicleCondition.OilCounts",()=>{
                if(!car.OilCounts){Add(engine,T("Система смазки","Lubrication"),T("Данные неприменимы","Not applicable"),Severity.Unknown,"VehicleCondition.OilCounts");return;}
                Number(engine,T("Давление масла","Oil pressure"),()=>car.OilPressureBar,"VehicleCondition.OilPressureBar"," bar");
                Flag(engine,T("Нет давления масла при работающем двигателе","No oil pressure while running"),()=>car.EngineRunningNow&&car.NoOilPressure,"VehicleCondition.NoOilPressure",T("Останови двигатель и проверь систему смазки.","Stop engine and inspect lubrication."),true);
                Flag(engine,T("Ослаблена сливная пробка","Loose drain plug"),()=>car.DrainPlugLoose,"VehicleCondition.DrainPlugLoose",T("Проверь сливную пробку.","Inspect drain plug."));
                Flag(engine,T("Отсутствует масляный поддон","Oil sump missing"),()=>car.SumpMissing,"VehicleCondition.SumpMissing",T("Проверь масляный поддон.","Inspect oil sump."),true);
                Leak(engine,LeakFluid.Oil);
            });
            Guard(engine,"VehicleCondition.HasValves",()=>{
                if(!car.HasValves)return;
                int valve=car.LoosestValve;
                Add(engine,T("Наиболее ослабленный клапан","Loosest valve"),valve.ToString(CultureInfo.InvariantCulture)+" raw",Severity.Info,"VehicleCondition.LoosestValve");
            });
        }
        if(Modelled(CarSystem.Cooling,engine))
        {
            Flag(engine,T("Кипит охлаждающая жидкость","Coolant boiling"),()=>car.CoolantBoiling,"VehicleCondition.CoolantBoiling",T("Проверь охлаждение после остывания.","Inspect cooling after engine cools."),true);
            Leak(engine,LeakFluid.Coolant);
        }
        Guard(elec,"VehicleCondition.ElectricsPowered",()=>Add(elec,T("Питание электрики","Electrical power"),car.ElectricsPowered?T("Есть","Available"):T("Нет","Unavailable"),Severity.Info,"VehicleCondition.ElectricsPowered"));
        Number(elec,T("Электрическая нагрузка","Electrical load"),()=>car.ElectricLoad,"VehicleCondition.ElectricLoad");
        Guard(elec,"VehicleCondition.AlternatorSlot",()=>{
            if(car.AlternatorSlot<0)return;
            Flag(elec,T("Привод генератора нарушен","Alternator drive incomplete"),()=>!car.BeltDriveWhole,"VehicleCondition.BeltDriveWhole",T("Проверь ремень и генератор.","Inspect belt and alternator."));
            Add(elec,T("Натяжение ремня","Belt tension"),car.HasBeltTension.ToString(),Severity.Info,"VehicleCondition.HasBeltTension");
            Number(elec,T("Состояние генератора","Alternator health"),()=>car.AlternatorHealth,"VehicleCondition.AlternatorHealth");
            Number(elec,T("Состояние ремня","Belt health"),()=>car.BeltHealth,"VehicleCondition.BeltHealth");
        });
        Guard(elec,"VehicleCondition.WetPartCount",()=>Add(elec,T("Мокрых деталей","Wet parts"),car.WetPartCount.ToString(CultureInfo.InvariantCulture),Severity.Info,"VehicleCondition.WetPartCount"));
        Guard(elec,"VehicleCondition.BatteryOnCar / NoBattery",()=>{
            var installed=car.BatteryOnCar();bool required=car.needsBattery;
            if(required && (car.NoBattery!=(installed==null)))
                Add(elec,T("Несогласованные данные АКБ","Inconsistent battery data"),"N/A",Severity.Unknown,"VehicleCondition.BatteryOnCar / NoBattery",T("Повтори сканирование после обновления состояния машины.","Rescan after the vehicle state updates."));
            else if(required && installed==null)
                Add(elec,T("Нет аккумулятора","Battery missing"),T("Обнаружено","Detected"),Severity.Warning,"VehicleCondition.BatteryOnCar / NoBattery",T("Проверь наличие аккумулятора.","Inspect battery installation."));
            if(installed!=null){Number(elec,T("Заряд установленного аккумулятора","Installed battery charge"),()=>installed.charge,"Battery.charge");Number(elec,T("Ёмкость аккумулятора","Battery capacity"),()=>installed.capacity,"Battery.capacity");}
            else if(required)Add(elec,T("Заряд установленного аккумулятора","Installed battery charge"),"N/A",Severity.Unknown,"VehicleCondition.BatteryOnCar");
        });
        if(Modelled(CarSystem.Brakes,brakes))
        {
            Number(brakes,T("Тормозная жидкость","Brake fluid"),()=>car.BrakeFluid,"VehicleCondition.BrakeFluid");
            Flag(brakes,T("Разомкнут тормозной контур","Brake circuit open"),()=>car.BrakeCircuitOpen,"VehicleCondition.BrakeCircuitOpen",T("Не используй транспорт до проверки тормозов.","Inspect brakes before driving."),true);
        }
        if(Modelled(CarSystem.Clutch,trans))
        {
            Number(trans,T("Износ сцепления","Clutch wear"),()=>car.ClutchWear,"VehicleCondition.ClutchWear");
            Number(trans,T("Сцепление: Grip","Clutch grip"),()=>car.ClutchGrip,"VehicleCondition.ClutchGrip");
        }
        if(Modelled(CarSystem.Engine,engine))
            Number(trans,T("Износ коробки передач","Gearbox wear"),()=>car.GearboxWear(),"VehicleCondition.GearboxWear");
        foreach(CarSystem system in Enum.GetValues(typeof(CarSystem))) Guard(health,"VehicleCondition.Health",()=>
        {if(!Modelled(system,health))return;float h=car.Health(system);Add(health,system.ToString(),Ui.Num(h)+" raw",float.IsFinite(h)?Severity.Info:Severity.Unknown,"VehicleCondition.Health("+system+")");});
        if(Modelled(CarSystem.Tyres,tyres))Guard(tyres,"VehicleCondition.WheelCount",()=>
        {
            int wheels=car.WheelCount;
            if(wheels<0||wheels>32)Add(tyres,T("Неполное сканирование","Partial scan"),wheels.ToString(CultureInfo.InvariantCulture),Severity.Unknown,"VehicleCondition.WheelCount");
            for(int i=0;i<Math.Min(wheels,32);i++)
            {
                int wheel=i;
                Guard(tyres,$"Wheel[{wheel}]",()=>{
                    string name=T("Колесо ","Wheel ")+(wheel+1);
                    if(car.RimBent(wheel))Add(tyres,name,T("Деформация диска","Bent rim"),Severity.Warning,"VehicleCondition.RimBent",T("Проверь колесный диск.","Inspect wheel rim."));
                    if(!car.HasTyre(wheel)){Add(tyres,name,T("Нет шины","No tyre"),Severity.Warning,"VehicleCondition.HasTyre");return;}
                    var tyre=car.TyreAt(wheel);Transform target=tyre!=null?tyre.transform:null;
                    float air=car.TyreAir(wheel),right=car.TyreRightBar(wheel),healthValue=car.TyreHealth(wheel);
                    Add(tyres,name,$"{T("состояние","health")} {Ui.Num(healthValue)} raw; {T("давление","pressure")} {Ui.Num(air)} raw / {Ui.Num(right)} target bar",float.IsFinite(air)&&float.IsFinite(right)&&float.IsFinite(healthValue)?Severity.Info:Severity.Unknown,"VehicleCondition.TyreHealth / TyreAir / TyreRightBar",target:target);
                    if(!car.TyreHoldsAir(wheel)||car.TyreRuined(wheel))Add(tyres,name,T("Шина повреждена / не держит воздух","Damaged tyre / does not hold air"),Severity.Warning,"VehicleCondition.TyreHoldsAir / TyreRuined",T("Проверь шину.","Inspect tyre."),target);

                });
            }
        });
        Guard(parts,"VehicleCondition.SlotCount",()=>
        {
            int total=car.SlotCount; int count=Math.Clamp(total,0,512);
            if(total<0||total>count)Add(parts,T("Неполное сканирование","Partial scan"),$"{count}/{total}",Severity.Unknown,"VehicleCondition.SlotCount");
            for(int i=0;i<count;i++)
            {
                int slot=i;Guard(parts,$"Slot[{slot}]",()=>{
                    var part=car.SlotPart(slot);var pivot=car.SlotPivot(slot);string key=car.SlotKey(slot)??$"Slot {slot}";
                    if(part==null){Add(parts,key,T("Пустой слот; обязательность неизвестна","Empty slot; requirement unknown"),Severity.Unknown,"VehicleCondition.SlotPart",T("Проверь, нужна ли деталь для этой комплектации.","Verify if required for this configuration."),pivot!=null?pivot.transform:null);return;}
                    var bolts=car.SlotBolts(slot);if(bolts==null){Add(parts,key,T("Данные креплений недоступны","Fastener data unavailable"),Severity.Unknown,"VehicleCondition.SlotBolts");return;}
                    foreach(var bolt in bolts)
                    {
                        if(seenBolts.Count>=4096){Add(parts,T("Неполное сканирование болтов","Partial fastener scan"),"4096",Severity.Unknown,"VehicleCondition.SlotBolts");break;}
                        if(bolt==null||!seenBolts.Add(bolt.GetInstanceID()))continue;
                        int stage=bolt.Stage,max=bolt.MaxStage;
                        if(max<=0||stage<0||stage>max){Add(parts,key+" / "+bolt.gameObject.name,T("Некорректная шкала болта","Invalid fastener stage"),Severity.Unknown,"Bolt.Stage / Bolt.MaxStage");continue;}
                        if(stage<max)Add(parts,key+" / "+bolt.gameObject.name,$"{T("Незатянут","Loose")}: {stage}/{max}",Severity.Warning,"Bolt.Stage / Bolt.MaxStage",T("Проверь затяжку крепления.","Inspect fastener tightness."),bolt.transform);
                    }
                });
            }
            Add(parts,T("Проверено болтов","Bolts inspected"),seenBolts.Count.ToString(CultureInfo.InvariantCulture),Severity.Info,"VehicleCondition.SlotBolts");
        });
        MechanicScan();
        BodyScan();
        if(loggedErrors>20)Plugin.Logger.LogWarning($"Diagnostic scan suppressed {loggedErrors-20} additional field warnings; each failed field is marked Unknown in the report.");
        return report;
    }
}
public sealed class DiagnosticsPanel:MonoBehaviour
{
    public DiagnosticsPanel(IntPtr ptr):base(ptr){}
    private bool open;
    private VehicleCondition selected;
    private Report report;
    private UnityEngine.SceneManagement.Scene scannedScene;
    private int scannedPlayer,scannedManager;
    private List<Finding> visible=new();
    private int firstVisible;
    private bool panelErrorLogged;
    private string status="";
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private string T(string ru,string en)=>Ui.T(Plugin.Language.Value,ru,en);
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private bool InRange(VehicleCondition v)
    {
        var p=PlayerController.Instance;var gm=GameManager.Instance;return gm!=null&&!gm.playerDead&&p!=null&&v!=null&&v.Started&&(p.transform.position-v.transform.position).sqrMagnitude<=Plugin.Range.Value*Plugin.Range.Value;
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private VehicleCondition Choose()
    {
        var p=PlayerController.Instance;var gm=GameManager.Instance;if(p==null||gm==null||gm.playerDead)return null;
        if(p.InVehicle&&p.currentVehicle!=null){var v=VehicleCondition.Of(p.currentVehicle);if(InRange(v))return v;}
        var cam=p.playerCamera;
        if(cam!=null&&Physics.Raycast(cam.transform.position,cam.transform.forward,out RaycastHit hit,Plugin.Range.Value))
        {
            var c=hit.collider;if(c!=null){var v=c.GetComponentInParent<VehicleCondition>();if(InRange(v))return v;var ctrl=c.GetComponentInParent<VehicleController>();if(ctrl!=null){v=VehicleCondition.Of(ctrl);if(InRange(v))return v;}}
        }
        VehicleCondition best=null;float d=Plugin.Range.Value*Plugin.Range.Value;
        // Scan only on explicit request; use game registry, no per-frame world traversal.
        var all=VehicleCondition.all;if(all==null)return null;
        int count=Math.Min(all.Count,4096);
        for(int i=0;i<count;i++){var v=all[i];if(v==null||!v.Started)continue;float dist=(v.transform.position-p.transform.position).sqrMagnitude;if(dist<=d){best=v;d=dist;}}
        return best;
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private void Scan()
    {
        report=null;selected=null;firstVisible=0;visible.Clear();
        var v=Choose();if(v==null||!v.Started){status=T("Нет доступного автомобиля рядом.","No ready vehicle nearby.");return;}
        selected=v;scannedPlayer=PlayerController.Instance.GetInstanceID();scannedManager=GameManager.Instance.GetInstanceID();scannedScene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();report=new Scanner(v,Plugin.Language.Value).Scan();RefreshVisible();status=T("Снимок данных. Ctrl+F12 — обновить.","Data snapshot. Ctrl+F12 to rescan.");
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private void RefreshVisible()
    {
        visible.Clear();
        if(report==null)return;
        foreach(var finding in report.Findings)if(finding.Level==Severity.Critical)visible.Add(finding);
        foreach(var finding in report.Findings)if(finding.Level==Severity.Warning)visible.Add(finding);
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private void Export()
    {
        if(report==null)return;var dir=Path.Combine(Paths.ConfigPath,"RedLife.AdvancedDiagnostics","reports");
        var path=LocalReport.WriteJson(dir,"diagnostics",report);status=T("Отчёт сохранён: ","Report saved: ")+Path.GetFileName(path);Plugin.Logger.LogInfo(path);
    }
    private void Update()
    {
        try
        {
            if(Ui.Press(Plugin.SwitchLanguage.Value))
            {
                Plugin.Language.Value=Ui.Russian(Plugin.Language.Value)?"en":"ru";
                if(open)Scan();
            }
            if(Ui.Press(Plugin.Toggle.Value)){open=!open;if(open)Scan();}
            if(!open)return;
            if(report!=null&&(!InRange(selected)||PlayerController.Instance.GetInstanceID()!=scannedPlayer||GameManager.Instance.GetInstanceID()!=scannedManager||scannedScene!=UnityEngine.SceneManagement.SceneManager.GetActiveScene())){report=null;selected=null;visible.Clear();status=T("Автомобиль вне зоны / сцена изменена.","Vehicle out of range / scene changed.");}
            if(Ui.Press(Plugin.Rescan.Value))Scan();
            if(Ui.Press(Plugin.Export.Value))Export();
            if(visible.Count>0)
            {
                float wheel=Input.mouseScrollDelta.y;
                if(wheel!=0f)
                {
                    int rows=Math.Max(1,((int)Math.Min(600,Screen.height-24)-120)/48);
                    firstVisible=Math.Clamp(firstVisible-(int)Math.Sign(wheel)*3,0,Math.Max(0,visible.Count-rows));
                }
            }
        }
        catch(Exception ex){report=null;selected=null;visible.Clear();status="Error: "+ex.Message;Plugin.Logger.LogError(ex);}
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private static Color Shade(Severity s)=>s switch{Severity.Critical=>Color.red,Severity.Warning=>Color.yellow,Severity.Unknown=>Color.gray,_=>Color.white};
    private void OnGUI()
    {
        try { DrawPanel(); }
        catch(Exception ex) { open=false; if(!panelErrorLogged){panelErrorLogged=true;Plugin.Logger.LogError("Panel disabled: "+ex);} }
    }
    [Il2CppInterop.Runtime.Attributes.HideFromIl2Cpp]
    private void DrawPanel()
    {
        if(!open)return;
        float w=Ui.Width(850),h=Math.Max(140,Math.Min(600,Screen.height-24)),y=44;
        GUI.Box(new Rect(12,12,w,h),"AdvancedDiagnostics 0.2.5");
        Ui.Line(24,ref y,w-24,T("Ctrl+F7 закрыть · Ctrl+F12 обновить · колесо мыши · Ctrl+End отчёт","Ctrl+F7 close · Ctrl+F12 rescan · mouse wheel · Ctrl+End report"));
        Ui.Line(24,ref y,w-24,$"Ctrl+F8  RU | EN  [{(Ui.Russian(Plugin.Language.Value)?"RU":"EN")}]",Color.cyan);
        Ui.Line(24,ref y,w-24,status,Color.yellow);
        if(report==null)return;
        Ui.Line(24,ref y,w-24,$"{report.Vehicle} · {report.CapturedUtc.ToLocalTime():HH:mm:ss} · {T("Проблем","Problems")}: {visible.Count}");
        if(visible.Count==0){Ui.Line(24,ref y,w-24,T("Подтверждённых проблем не найдено.","No detected problems."));return;}
        int rows=Math.Max(1,(int)(h-y-12)/48);
        firstVisible=Math.Clamp(firstVisible,0,Math.Max(0,visible.Count-rows));
        for(int i=firstVisible;i<Math.Min(visible.Count,firstVisible+rows);i++)
        {
            var row=visible[i];float lineY=y+(i-firstVisible)*48;
            var old=GUI.contentColor;
            try {GUI.contentColor=Shade(row.Level);GUI.Label(new Rect(24,lineY,w-48,22),$"{row.Name}: {row.Value}");}
            finally {GUI.contentColor=old;}
            if(!string.IsNullOrWhiteSpace(row.Advice))GUI.Label(new Rect(38,lineY+22,w-62,22),row.Advice);
        }
    }
}
