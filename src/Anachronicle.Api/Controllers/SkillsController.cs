using System.IO.Compression;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace Anachronicle.Api.Controllers;

/// <summary>
/// REST controller serving a Markdown index of packaged agent skills and downloadable <c>.zip</c> bundles.
/// </summary>
[ApiController]
[Route("skills")]
public class SkillsController : ControllerBase
{
    private const string DefaultSkillFile = "SKILL.md";
    private const string SkillsDirectoryName = "skills";

    private readonly string _skillsRoot;

    /// <summary>
    /// Initializes a new instance of the <see cref="SkillsController"/> class.
    /// </summary>
    public SkillsController()
    {
        _skillsRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, SkillsDirectoryName));
    }

    /// <summary>
    /// Returns a Markdown README listing all packaged agent skills and their <c>.zip</c> download endpoints.
    /// </summary>
    /// <returns>An HTTP 200 Markdown document describing available skills and installation instructions.</returns>
    [HttpGet]
    [Produces("text/markdown")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult GetSkillsReadme()
    {
        var skillNames = Directory.Exists(_skillsRoot)
            ? Directory
                .EnumerateDirectories(_skillsRoot)
                .Select(dir => new DirectoryInfo(dir))
                .Where(dir => System.IO.File.Exists(Path.Combine(dir.FullName, DefaultSkillFile)))
                .Select(dir => dir.Name)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList()
            : [];

        var sb = new StringBuilder()
            .AppendLine("# Anachronicle Agent Skills")
            .AppendLine()
            .AppendLine("Download any packaged skill archive and extract it into `.agents/skills/<name>/`:")
            .AppendLine();

        if (skillNames.Count == 0)
        {
            sb.AppendLine("_No skills packaged._");
        }
        else
        {
            foreach (var name in skillNames)
            {
                sb.AppendLine($"- **{name}**: [`/skills/{name}.zip`](/skills/{name}.zip)");
            }
        }

        return Content(sb.ToString().TrimEnd(), "text/markdown; charset=utf-8");
    }

    /// <summary>
    /// Packages and downloads a skill folder as a <c>.zip</c> archive.
    /// </summary>
    /// <param name="skillName">The skill folder name.</param>
    /// <returns>A <c>.zip</c> archive of the skill folder, or HTTP 400/404 if invalid or missing.</returns>
    [HttpGet("{skillName}.zip")]
    [Produces("application/zip")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DownloadSkillArchive(string skillName)
    {
        if (string.IsNullOrWhiteSpace(skillName) || skillName.Contains("..", StringComparison.Ordinal) ||
            skillName.Contains('/') || skillName.Contains('\\'))
        {
            return BadRequest();
        }

        var skillDirectory = Path.GetFullPath(Path.Combine(_skillsRoot, skillName));
        if (!IsWithinRoot(skillDirectory, _skillsRoot))
        {
            return BadRequest();
        }

        if (!Directory.Exists(skillDirectory) ||
            !System.IO.File.Exists(Path.Combine(skillDirectory, DefaultSkillFile)))
        {
            return NotFound();
        }

        using var memoryStream = new MemoryStream();
        ZipFile.CreateFromDirectory(skillDirectory, memoryStream, CompressionLevel.Optimal, includeBaseDirectory: false);
        return File(memoryStream.ToArray(), "application/zip", $"{skillName}.zip");
    }

    private static bool IsWithinRoot(string candidatePath, string rootPath)
    {
        var normalizedRoot = rootPath.EndsWith(Path.DirectorySeparatorChar)
            ? rootPath
            : rootPath + Path.DirectorySeparatorChar;

        return candidatePath.StartsWith(normalizedRoot, StringComparison.Ordinal);
    }
}
