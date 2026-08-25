$path = "PathoSoft\PathoSoft.csproj"
[xml]$proj = Get-Content -Path $path
$compileGroup = $proj.Project.ItemGroup | Where-Object { $_.Compile } | Select-Object -First 1
if (-not $compileGroup) { throw "Compile item group not found." }
$resourceGroup = $proj.Project.ItemGroup | Where-Object { $_.EmbeddedResource } | Select-Object -First 1
if (-not $resourceGroup) { throw "EmbeddedResource item group not found." }

function Ensure-Compile($include, $dependentUpon, $subType) {
    if ($compileGroup.Compile | Where-Object { $_.Include -eq $include }) { return }
    $node = $proj.CreateElement("Compile")
    $null = $node.SetAttribute("Include", $include)
    if ($dependentUpon) {
        $dep = $proj.CreateElement("DependentUpon")
        $dep.InnerText = $dependentUpon
        $null = $node.AppendChild($dep)
    }
    if ($subType) {
        $sub = $proj.CreateElement("SubType")
        $sub.InnerText = $subType
        $null = $node.AppendChild($sub)
    }
    $null = $compileGroup.AppendChild($node)
}

function Ensure-Resource($include, $dependentUpon) {
    if ($resourceGroup.EmbeddedResource | Where-Object { $_.Include -eq $include }) { return }
    $node = $proj.CreateElement("EmbeddedResource")
    $null = $node.SetAttribute("Include", $include)
    if ($dependentUpon) {
        $dep = $proj.CreateElement("DependentUpon")
        $dep.InnerText = $dependentUpon
        $null = $node.AppendChild($dep)
    }
    $sub = $proj.CreateElement("SubType")
    $sub.InnerText = "Designer"
    $null = $node.AppendChild($sub)
    $null = $resourceGroup.AppendChild($node)
}

Ensure-Compile "PhanQuyen\frmPQFunctionSync.cs" $null "Form"
Ensure-Compile "PhanQuyen\frmPQFunctionSync.Designer.cs" "frmPQFunctionSync.cs" $null
Ensure-Compile "PhanQuyen\frmPQActionSync.cs" $null "Form"
Ensure-Compile "PhanQuyen\frmPQActionSync.Designer.cs" "frmPQActionSync.cs" $null
Ensure-Compile "PhanQuyen\frmPQUserPermission.cs" $null "Form"
Ensure-Compile "PhanQuyen\frmPQUserPermission.Designer.cs" "frmPQUserPermission.cs" $null
Ensure-Compile "PhanQuyen\frmPQCopyPermission.cs" $null "Form"
Ensure-Compile "PhanQuyen\frmPQCopyPermission.Designer.cs" "frmPQCopyPermission.cs" $null

Ensure-Resource "PhanQuyen\frmPQFunctionSync.resx" "frmPQFunctionSync.cs"
Ensure-Resource "PhanQuyen\frmPQActionSync.resx" "frmPQActionSync.cs"
Ensure-Resource "PhanQuyen\frmPQUserPermission.resx" "frmPQUserPermission.cs"
Ensure-Resource "PhanQuyen\frmPQCopyPermission.resx" "frmPQCopyPermission.cs"

$proj.Save($path)
