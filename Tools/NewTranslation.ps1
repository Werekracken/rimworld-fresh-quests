<#
.SYNOPSIS
  Makes the files for a new translation, filled in with the English text, ready to be translated.

.DESCRIPTION
  Copies the English text from Languages/English and from the defs into Languages/<Language>, laid out
  the way RimWorld needs it. TRANSLATING.md explains what to do with them.

  It never changes a file that's already there. Run it again to get files that have been added since.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File ./Tools/NewTranslation.ps1 French
#>
param([Parameter(Mandatory)] [string] $Language)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$languages = Join-Path $root 'Languages'
$target = Join-Path $languages $Language
if ($Language -eq 'English') { throw 'English is the language to translate from.' }

# In the game's own kinds of def, these hold text. In my stories, everything does, except for these.
$gameText = 'label', 'description', 'jobString', 'reportString', 'gerund', 'verb', 'useLabel'
$notStoryText = 'defName', 'label', 'minTechLevel', 'afterLost', 'afterRepaid'

function Add-Text([System.Xml.XmlElement] $node, [string] $path, [bool] $isStory, [System.Text.StringBuilder] $out) {
    if ($node.LocalName -eq 'rulesStrings') {
        # RimWorld lets a translation replace the whole list, so it can have more or fewer lines.
        [void] $out.AppendLine("  <$path>")
        foreach ($child in $node.ChildNodes) {
            if ($child.NodeType -in 'Element', 'Comment') { [void] $out.AppendLine("    $($child.OuterXml)") }
        }
        [void] $out.AppendLine("  </$path>")
        return
    }
    $children = @($node.ChildNodes | Where-Object { $_.NodeType -eq 'Element' })
    if ($children.Count -eq 0) {
        # An item in a list goes by the name of the list.
        $name = if ($node.LocalName -eq 'li') { $node.ParentNode.LocalName } else { $node.LocalName }
        if ($node.InnerXml -and $(if ($isStory) { $name -notin $notStoryText } else { $name -in $gameText })) {
            [void] $out.AppendLine("  <$path>$($node.InnerXml)</$path>")
        }
        return
    }
    $index = 0
    foreach ($child in $children) {
        $step = $child.LocalName
        if ($step -eq 'li') {
            # A def can inherit comps from the game, so their numbers aren't known here. RimWorld also accepts the
            # comp's name, such as CompUsable for CompProperties_Usable.
            $class = $child.GetAttribute('Class')
            $step = if ($class -like 'CompProperties_*') { $class -replace '^CompProperties_', 'Comp' } else { $index }
            $index++
        }
        Add-Text $child "$path.$step" $isStory $out
    }
}

function Save-New([string] $path, [string] $text) {
    if (Test-Path -LiteralPath $path) {
        Write-Host "Already there: $path"
        return
    }
    New-Item -ItemType Directory -Force -Path (Split-Path $path -Parent) | Out-Null
    # XML allows ">" as it is, which is easier to read in "->".
    [System.IO.File]::WriteAllText($path, $text.Replace('&gt;', '>'))
    Write-Host "Made: $path" -ForegroundColor Green
}

foreach ($file in Get-ChildItem (Join-Path $languages 'English\Keyed') -Filter *.xml) {
    Save-New (Join-Path $target "Keyed\$($file.Name)") ([System.IO.File]::ReadAllText($file.FullName))
}

foreach ($file in Get-ChildItem (Join-Path $root 'Defs') -Filter *.xml -Recurse) {
    $xml = New-Object System.Xml.XmlDocument
    $xml.Load($file.FullName)
    # RimWorld wants a folder for each kind of def.
    $byType = [ordered]@{}
    $comments = New-Object System.Text.StringBuilder
    foreach ($def in $xml.DocumentElement.ChildNodes) {
        if ($def.NodeType -eq 'Comment') {
            [void] $comments.AppendLine().AppendLine("  $($def.OuterXml)")
        }
        if ($def.NodeType -ne 'Element') { continue }
        $out = New-Object System.Text.StringBuilder
        Add-Text $def $def.SelectSingleNode('defName').InnerText $def.LocalName.StartsWith('FreshQuests.') $out
        if ($out.Length -gt 0) {
            if (-not $byType.Contains($def.LocalName)) { $byType[$def.LocalName] = New-Object System.Text.StringBuilder }
            [void] $byType[$def.LocalName].Append($comments).AppendLine().Append($out)
        }
        [void] $comments.Clear()
    }
    foreach ($type in $byType.Keys) {
        Save-New (Join-Path $target "DefInjected\$type\$($file.Name)") "<?xml version=`"1.0`" encoding=`"utf-8`"?>`r`n<LanguageData>`r`n$($byType[$type])`r`n</LanguageData>`r`n"
    }
}
