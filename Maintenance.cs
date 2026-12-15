using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.IO.Compression;
namespace StudioCollections;
public sealed partial class StudiosController {
 static string CacheRoot=>Path.Combine(Plugin.MediaRoot,"cache-v6");
 [HttpGet("admin/diagnostics"),Authorize(Policy="RequiresElevation")] public IActionResult Diagnostics(){lock(Gate){var files=Directory.Exists(CacheRoot)?new DirectoryInfo(CacheRoot).GetFiles("*.json"):Array.Empty<FileInfo>();return Ok(new { cacheEnabled=false, entries=files.Length, bytes=files.Sum(f=>f.Length), groups=P.Configuration.Groups.Count, visibleGroups=P.Configuration.Groups.Count(g=>g.Visible), studioIds=P.Configuration.Groups.SelectMany(g=>g.StudioIds).Distinct().Count() });}}
 [HttpDelete("admin/cache"),Authorize(Policy="RequiresElevation")] public IActionResult ClearCache(){lock(Gate){if(Directory.Exists(CacheRoot))Directory.Delete(CacheRoot,true);return NoContent();}}
 [HttpGet("admin/backup"),Authorize(Policy="RequiresElevation")] public IActionResult Backup(){lock(Gate){var path=Path.Combine(Path.GetTempPath(),"studio-collections-"+Guid.NewGuid().ToString("N")+".zip");try{using(var zip=ZipFile.Open(path,ZipArchiveMode.Create)){var entry=zip.CreateEntry("configuration.json");using(var writer=new StreamWriter(entry.Open()))writer.Write(JsonSerializer.Serialize(new { schema=1,settings=new Settings{SectionTitle=P.Configuration.SectionTitle,VideoDevices=P.Configuration.VideoDevices,ShowCounts=P.Configuration.ShowCounts,HideEmptyGroups=P.Configuration.HideEmptyGroups,RandomOrder=P.Configuration.RandomOrder},groups=P.Configuration.Groups }));if(Directory.Exists(Plugin.MediaRoot))foreach(var dir in Directory.GetDirectories(Plugin.MediaRoot)){if(!Guid.TryParse(Path.GetFileName(dir),out var id))continue;foreach(var f in Directory.GetFiles(dir)){var name=Path.GetFileName(f);if(new[]{"logo.png","logo.jpg","logo.webp","video.mp4","video.webm"}.Contains(name))zip.CreateEntryFromFile(f,"media/"+id.ToString("N")+"/"+name,CompressionLevel.NoCompression);}}}var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,4096,FileOptions.DeleteOnClose);return File(stream,"application/zip","studio-collections-backup.zip");}catch{System.IO.File.Delete(path);throw;}}}
}