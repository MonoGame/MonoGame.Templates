# MonoGame.Templates

MonoGame repo to hold our project/item templates.

## Project Templates

> [!NOTE]
>
> When creating your projects from these templates, use commands like `dotnet new mgdesktopgl4 -n {SomeName}`.

| Name | Short Code | Description |
| - | - | - |
| MonoGame "EmptyGame" template | monogame / mg-emptygame | A single template for creating a multi-platform game project, including the Content Builder. |
| Web | mgweb | [A blank Web MonoGame project](https://docs.monogame.net/articles/getting_started/web.html) |
| Android | mgandroid | A blank Android MonoGame project |
| Cross-Platform desktop (GL4) | mgdesktopgl4 | A blank Desktop GL4 MonoGame project |
| Cross-Platform desktop (Vulkan) | mgdesktopvk | A blank Desktop Vulkan MonoGame project |
| Cross-Platform desktop | mgdesktopgl | A blank Desktop GL MonoGame project |
| iOS | mgios | A blank iOS MonoGame project |
| Windows DirectX12 | mgwindowsdx12 | A blank Windows DX12 MonoGame project |
| Windows DirectX11 | mgwindowsdx | A blank Windows DX11 MonoGame project |
| Game Library | mglib | A blank MonoGame class library project, including MG references. |
| Content Builder Project | mgcb | A template Content Builder project, with default Builder script and Assets folder. |
| Content Pipeline Extension | mgpipeline | A template Content Pipeline Extension project. |

## Creating a project with no Content

Each of the platform project templates also includes an option to **Exclude** the content project (included by default).  To create a project without a Content Project simply provide the `--no-content` argument, for example:

`dotnet new mgdesktopgl4 -n MyGame --no-content`

This will generate the same project without the attached content project or a `slnx` solution file.

> [!NOTE]
> This does not include the libraries and item templates or the "Empty Game" project.

## Rules for Project Naming

You **MUST** follow the standard .NET conventions when naming projects:

- Do NOT use numbers as the 1st character of the name of your project. These will be replaced by underscores, `_`, and will break the templates.
- Do NOT begin with a special character
- Spaces are not allowed; they will be replaced with underscores, `_`, which will break the template.

## Item Templates

> [!NOTE]
> When creating your items from these templates, use commands like `dotnet new mgsf -n {SomeName}`.

| Name | Short Code | Description |
| - | - | - |
| Sprite Font template | mgsf | SpriteFont item template for Content Projects |
| Content Pipeline Extension | mgpipelineitem | A template Content Pipeline Extension Item set (importer/processor) |

> [!TIP]
>
> The SpriteFont template also includes a default Font file, to include it when creating an item, use the `--IncludeFont` argument.
>
> `dotnet new mgsf -n {SomeName} --IncludeFont`
>
> *Note* This will error if the font file already exists in the directory.

> [!TIP]
> We recommend when using the "Content Pipeline Extension" Item template, to also use the `-o` argument to place it in its own folder.  Not mandatory.
>
> e.g.
> `dotnet new mgpipelineitem -n {SomeName} -o {SomeFolderName}`

## A note about .NET versions

All the current MonoGame templates target `.NET 10`.  If you have `.NET 11` installed, then you will need to use the `net 10` wasm tools (or upgrade the project to `.NET 11`) for web, as it has a specific workload requirement.

`dotnet workload install wasm-tools-net10` instead of `dotnet workload install wasm-tools`

## Support and Contributions

If you think you have found a bug or have a feature request, use our [issue tracker](https://github.com/MonoGame/MonoGame.Templates/issues). Before opening a new issue, please search to see if your problem has already been reported. Try to be as detailed as possible in your issue reports.

If you need help using MonoGame or have other questions we suggest you post on [GitHub discussions](https://github.com/MonoGame/MonoGame/discussions) page or [Discord server](https://discord.gg/monogame). Please do not use the issue tracker for personal support requests.

If you are interested in contributing fixes or features to MonoGame, please read the MonoGame [contributors guide](https://github.com/MonoGame/MonoGame/blob/develop/CONTRIBUTING.md) first.

### Subscription

If you would like to help the project by supporting us financially, or consider supporting us via a subscription for the price of a monthly coffee.

There are several options on our [Donation Page](https://monogame.net/donate/).
