global using BTD_Mod_Helper.Extensions;
using MelonLoader;
using BTD_Mod_Helper;
using IchigoKurosaki;

[assembly: MelonInfo(typeof(IchigoKurosaki.IchigoKurosaki), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace IchigoKurosaki;

public class IchigoKurosaki : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<IchigoKurosaki>("IchigoKurosaki loaded!");
    }
}