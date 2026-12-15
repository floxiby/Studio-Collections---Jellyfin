using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace StudioCollections;
[ApiController, Route("StudioCollections")]
public sealed partial class StudiosController : ControllerBase {
 static readonly object Gate=new(); static Plugin P=>Plugin.Instance!;
 [HttpGet("script"),AllowAnonymous] public IActionResult Script()=>File(typeof(Plugin).Assembly.GetManifestResourceStream("StudioCollections.studio.js")!,"text/javascript");
 [HttpGet("groups"),Authorize] public IActionResult Groups(){lock(Gate)return Ok(P.Configuration.Groups.Select(Normalize).Where(g=>g.Visible).OrderBy(g=>g.Order).ToArray());}
 [HttpGet("admin/groups"),Authorize(Policy="RequiresElevation")] public IActionResult All(){lock(Gate)return Ok(P.Configuration.Groups.Select(Normalize).OrderBy(g=>g.Order).ToArray());}
 [HttpPut("admin/groups"),Authorize(Policy="RequiresElevation")] public IActionResult Save([FromBody] List<Group> groups){if(groups==null||groups.Count>200 || groups.Any(g=>g==null||g.StudioIds==null||g.Id==Guid.Empty||string.IsNullOrWhiteSpace(g.Name)||g.Name.Length>120||g.StudioIds.Count==0||g.StudioIds.Count>100||g.StudioIds.Contains(Guid.Empty)||!Safe(g.Logo)||!Safe(g.Video)||!ValidMedia(g))||groups.Select(g=>g.Id).Distinct().Count()!=groups.Count)return BadRequest(); lock(Gate){foreach(var g in groups){Normalize(g);g.StudioIds=g.StudioIds.Distinct().ToList();}var c=P.Configuration;c.Groups=groups;P.UpdateConfiguration(c);}return Ok();}
 public sealed class Settings { public string SectionTitle {get;set;}="Studios"; public string VideoDevices {get;set;}="desktop"; public bool ShowCounts {get;set;} public bool HideEmptyGroups {get;set;}=false; public bool RandomOrder {get;set;} }
 [HttpGet("settings"),Authorize] public IActionResult GetSettings(){lock(Gate)return Ok(new Settings{SectionTitle=P.Configuration.SectionTitle,VideoDevices=P.Configuration.VideoDevices,ShowCounts=P.Configuration.ShowCounts,HideEmptyGroups=P.Configuration.HideEmptyGroups,RandomOrder=P.Configuration.RandomOrder});}
 [HttpPut("admin/settings"),Authorize(Policy="RequiresElevation")] public IActionResult SetSettings([FromBody] Settings settings){if(string.IsNullOrWhiteSpace(settings.SectionTitle)||settings.SectionTitle.Length>100||settings.VideoDevices is not ("desktop" or "all" or "none"))return BadRequest();lock(Gate){var c=P.Configuration;c.SectionTitle=settings.SectionTitle.Trim();c.VideoDevices=settings.VideoDevices;c.ShowCounts=settings.ShowCounts;c.HideEmptyGroups=settings.HideEmptyGroups;c.RandomOrder=settings.RandomOrder;P.UpdateConfiguration(c);}return Ok();}
 // Persistent cache contains only public preset names, never user library results.
 [HttpGet("presets"),Authorize] public IActionResult PresetIndex(){lock(Gate){return Ok(Presets.OrderBy(x=>x).ToArray());}}
 static readonly HashSet<string> Presets=new(StringComparer.Ordinal){"columbia-pictures","dc","disney","dreamworks-animation","lucasfilm-ltd","marvel-studios","netflix","paramount-pictures","pixar","universal","walt-disney-pictures","warner-bros-pictures"};
 static Group Normalize(Group g){var n=g.Name.ToLowerInvariant();if(string.IsNullOrEmpty(g.Preset))g.Preset=n.Contains("marvel")?"marvel-studios":n.Contains("dreamworks")?"dreamworks-animation":n.Contains("lucasfilm")?"lucasfilm-ltd":n.Contains("warner")?"warner-bros-pictures":n.Contains("paramount")?"paramount-pictures":n.Contains("columbia")?"columbia-pictures":n.Contains("walt disney")?"walt-disney-pictures":n.Contains("disney")?"disney":Presets.Contains(n)?n:"";if(string.IsNullOrEmpty(g.LogoMode))g.LogoMode=string.IsNullOrEmpty(g.Logo)?"default":"url";if(string.IsNullOrEmpty(g.VideoMode))g.VideoMode=string.IsNullOrEmpty(g.Video)?"default":"url";return g;}
 static bool ValidMedia(Group g)=> (string.IsNullOrEmpty(g.Preset)||Presets.Contains(g.Preset)) && new[]{g.LogoMode,g.VideoMode}.All(m=>m is "" or "default" or "local" or "url" or "none") && (string.IsNullOrEmpty(g.Color)||System.Text.RegularExpressions.Regex.IsMatch(g.Color,"^#[0-9a-fA-F]{6}$"));
 // Optional external presets: installed DLL folder first, persistent Jellyfin data second,
 // embedded custom-build resources last. Whitelisted names prevent path traversal.
 [HttpGet("preset/{name}/{kind}"),AllowAnonymous]
 public IActionResult Preset(string name,string kind)
 {
     if(!Presets.Contains(name)||kind is not ("logo" or "video"))return NotFound();
     var ext=kind=="logo"?"webp":"mp4";
     var filename=name+"."+ext;
     var mime=kind=="logo"?"image/webp":"video/mp4";
     var pluginFolder=Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
     var dataPath=Path.GetDirectoryName(Plugin.MediaRoot);
     var parentDataPath=dataPath==null?null:Directory.GetParent(dataPath)?.FullName;
     var folders=new[]{
         pluginFolder==null?null:Path.Combine(pluginFolder,"presets"),
         Path.Combine(Plugin.MediaRoot,"presets"),
         parentDataPath==null?null:Path.Combine(parentDataPath,"StudioCollectionsMedia","presets")
     };
     foreach(var folder in folders)
     {
         if(string.IsNullOrEmpty(folder))continue;
         var path=Path.Combine(folder,filename);
         if(System.IO.File.Exists(path))
         {
             Response.Headers["X-Content-Type-Options"]="nosniff";
             return PhysicalFile(path,mime,enableRangeProcessing:true);
         }
     }
     var stream=typeof(Plugin).Assembly.GetManifestResourceStream($"StudioCollections.presets.{name}.{ext}");
     if(stream==null)return NotFound();
     Response.Headers["X-Content-Type-Options"]="nosniff";
     return File(stream,mime,enableRangeProcessing:true);
 }
 // Administrative diagnostic: show actual directories and which expected files are present.
 [HttpGet("admin/preset-diagnostics"),Authorize(Policy="RequiresElevation")]
 public IActionResult PresetDiagnostics()
 {
     var dllFolder=Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
     var dataPath=Path.GetDirectoryName(Plugin.MediaRoot);
     var parentDataPath=dataPath==null?null:Directory.GetParent(dataPath)?.FullName;
     var folders=new[]{
         dllFolder==null?null:Path.Combine(dllFolder,"presets"),
         Path.Combine(Plugin.MediaRoot,"presets"),
         parentDataPath==null?null:Path.Combine(parentDataPath,"StudioCollectionsMedia","presets")
     }.Where(f=>!string.IsNullOrEmpty(f)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
     return Ok(new {
         paths=folders.Select(f=>new {
             directory=f,
             exists=Directory.Exists(f),
             files=Presets.OrderBy(n=>n).SelectMany(n=>new[]{n+".webp",n+".mp4"})
                 .Where(n=>System.IO.File.Exists(Path.Combine(f!,n))).ToArray()
         }).ToArray(),
         expectedNames=Presets.OrderBy(n=>n).ToArray()
     });
 }
 [HttpGet("media/{id:guid}/{kind}"),AllowAnonymous] public IActionResult Media(Guid id,string kind){if(kind is not ("logo" or "video"))return NotFound();var dir=Path.Combine(Plugin.MediaRoot,id.ToString("N"));if(!Directory.Exists(dir))return NotFound();var file=Directory.GetFiles(dir,kind+".*").FirstOrDefault(f=> (kind=="logo"?new[]{".png",".jpg",".webp"}:new[]{".mp4",".webm"}).Contains(Path.GetExtension(f)));if(file==null)return NotFound();var mime=Path.GetExtension(file) switch {".png"=>"image/png",".jpg"=>"image/jpeg",".webp"=>"image/webp",".mp4"=>"video/mp4",".webm"=>"video/webm",_=>"application/octet-stream"};Response.Headers["X-Content-Type-Options"]="nosniff";return PhysicalFile(file,mime,enableRangeProcessing:true);}
 [HttpPost("admin/media/{id:guid}/{kind}"),Authorize(Policy="RequiresElevation"),RequestSizeLimit(105000000),RequestFormLimits(MultipartBodyLengthLimit=105000000)] public async Task<IActionResult> Upload(Guid id,string kind,[FromForm] Microsoft.AspNetCore.Http.IFormFile file){if(id==Guid.Empty||file==null||kind is not ("logo" or "video"))return BadRequest();var ext=Path.GetExtension(file.FileName).ToLowerInvariant();if(ext==".jpeg")ext=".jpg";if(file.Length==0||file.Length>(kind=="logo"?10000000:100000000)||!(kind=="logo"?new[]{".png",".jpg",".webp"}:new[]{".mp4",".webm"}).Contains(ext))return BadRequest("Format ou taille invalide");var dir=Path.Combine(Plugin.MediaRoot,id.ToString("N"));var temp=Path.Combine(dir,Guid.NewGuid().ToString("N")+".tmp");try{Directory.CreateDirectory(dir);await using(var output=System.IO.File.Create(temp))await file.CopyToAsync(output);lock(Gate){var target=Path.Combine(dir,kind+ext);System.IO.File.Move(temp,target,true);foreach(var old in Directory.GetFiles(dir,kind+".*"))if(old!=target)System.IO.File.Delete(old);}if(!System.IO.File.Exists(Path.Combine(dir,kind+ext)))return StatusCode(500,"Fichier non enregistré");return Ok(new { id, kind, size=file.Length });}catch(IOException){return StatusCode(500,"Erreur de stockage du média");}catch(UnauthorizedAccessException){return StatusCode(500,"Accès au stockage refusé");}finally{if(System.IO.File.Exists(temp))System.IO.File.Delete(temp);}}
 static bool Safe(string s)=>string.IsNullOrEmpty(s)||(s.Length<2048&&Uri.TryCreate(s,UriKind.Absolute,out var u)&&u.Scheme=="https"&&string.IsNullOrEmpty(u.UserInfo));
}