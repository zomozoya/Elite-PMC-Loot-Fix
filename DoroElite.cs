using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using Pool = System.Collections.Generic.Dictionary<SPTarkov.Server.Core.Models.Common.MongoId,double>;
namespace DoroElite;
public sealed record ModMetadata : IModMetadata {
 public string ModGuid {get;init;} = "local.doro.eliteconsumables";
 public string Name {get;init;} = "Doro Elite PMC Consumables";
 public string Author {get;init;} = "Doro";
 public List<string> Contributors {get;init;}
 public SemanticVersioning.Version Version {get;init;} = new("1.0.0");
 public SemanticVersioning.Range SptVersion {get;init;} = new("5.0.1");
 public bool HasPrepatcher {get;init;}
 public List<string> Incompatibilities {get;init;}
 public Dictionary<string,SemanticVersioning.Range> ModDependencies {get;init;}
 public string Url {get;init;}
 public string License {get;init;} = "MIT";
}
[Injectable(InjectionType.Singleton, 1000001)]
public sealed class EliteFix(BotTable bots) : IOnLoad {
 public Task OnLoadAsync(CancellationToken cancellationToken) {
  foreach(var role in new[]{"pmcusec","pmcbear"}) {
   if(!bots.Types.TryGetValue(role,out var bot) || bot.DifficultyVariants == null ||
      !bot.DifficultyVariants.TryGetValue("impossible",out var v) ||
      v.BotGeneration?.Items is not {} g || v.BotInventory?.Items is not {} pools) {
    Console.WriteLine($"[DoroElite] {role} skipped: missing impossible preset"); continue;
   }
   Restore(role,"healing",g.Healing,pools.TacticalVest,"544fb45d4bdc2dee738b4568","5e8488fa988a8701445df1e4","5af0454c86f7746bf20992e8");
   Restore(role,"stims",g.Stims,pools.TacticalVest,"5c0e533786f7747fa23f4d47","5c0e534186f7747fa1419867");
   string[] grenades = role == "pmcusec"
     ? ["58d3db5386f77426186285a0","617aa4dd8166f034d57de9c5","5710c24ad2720bc3458b45a3","5448be9a4bdc2dfd2f8b456a"]
     : ["5710c24ad2720bc3458b45a3","5e32f56fcb6d5863cc5e5ee4","617fd91e5539a84ec44ce155","5448be9a4bdc2dfd2f8b456a","618a431df1eb8e24b8741deb"];
   Restore(role,"grenades",g.Grenades,pools.Pockets,grenades);
  }
  return Task.CompletedTask;
 }
 static void Restore(string role,string group,GenerationData data,Pool source,params string[] ids) {
  var tag = $"[DoroElite] {role}/impossible {group}";
  if(data == null || source == null || data.Whitelist?.Count > 0) {
   Console.WriteLine($"{tag} skipped: missing data or existing whitelist"); return;
  }
  var result=new Pool();
  foreach(string id in ids) {
   if(!source.TryGetValue(id,out var weight) || !double.IsFinite(weight) || weight<=0) {
    Console.WriteLine($"{tag} skipped: invalid preset entry {id}"); return;
   }
   result.Add(id,weight);
  }
  data.Whitelist=result;
  Console.WriteLine($"{tag} restored ({result.Count})");
 }
}
