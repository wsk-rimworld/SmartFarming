# Smart Farming (workspace 1.7 build)

A RimWorld 1.7 build of **Smart Farming** by **Owlchemist** ([original repo](https://github.com/Owlchemist/smart-farming), MIT, see `LICENSE`), from the source shipped in **Smart Farming Continued** ([Workshop 3220129183](https://steamcommunity.com/sharedfiles/filedetails/?id=3220129183)), which carried it through 1.5 and 1.6. All credit for the mod goes to them; translations are from the original contributors (German by Dimos). `LICENSE` is the original repo's file as published, copyright line included; the Continued download adds no licence of its own.

## Branches

- `main`: the Workshop snapshot of Smart Farming Continued, unchanged.
- `local-build`: the workspace build overlay. A net10 project compiles `Source/*.cs` against the workspace's Krafs 1.7 and Harmony 3 references, and deploys as `SmartFarming-local`, named "Smart Farming [local]", without `PublishedFileId.txt`.
- `fix/*`: one fix each, off `main`; `play/integrated` is `local-build` plus every fix, rebuilt by `_workspace/bootstrap.ps1 -Integrate`.

## Same packageId as the Workshop copy

The packageId stays `Owlchemist.SmartFarming`, and the assembly and type names stay as they were, so Farming Hysteresis loads its Smart Farming integration and saves made with the Workshop copy keep their zone settings. It replaces the Workshop item in place: never enable both.
