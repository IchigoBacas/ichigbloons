using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace IchigoKurosaki;

/// <summary>
/// Torre base do Ichigo Kurosaki.
/// Usa a Ninja Monkey como base de clonagem (visual/hitbox de referência) - troca o "CloneFrom"
/// e os sprites depois de teres arte própria (ver pasta de Resources do mod).
/// </summary>
public class IchigoTower : ModTower
{
    // Base: espadachim corpo-a-corpo com alcance médio, como o Ichigo com a Zangetsu.
    public override string BaseTower => TowerType.NinjaMonkey;
    public override int BaseTier => 0;

    public override string DisplayName => "Ichigo Kurosaki";
    public override string Description =>
        "Um Shinigami substituto que corta bloons com a Zangetsu. " +
        "Evolui em 3 caminhos: Getsuga Tenshou, Bankai e Hollow Mask.";

    public override int Cost => 600;
    public override TowerSet TowerSet => TowerSet.Primary; // ajusta depois se quiseres noutro grupo

    // Stats base (antes de qualquer upgrade)
    public override float Range => 40f;
    public override float AttackSpeed => 0.8f;
    public override int Pierce => 2;

    // TODO: troca por sprites próprios do Ichigo quando tiveres a arte (PNG na pasta Resources,
    // referenciada como "IchigoKurosaki.Resources.ichigo_icon.png" nos atributos ModTexture).
    public override string Icon => "Icon";
    public override string Portrait => "Icon";

    public override int TopPathUpgrades => 5;    // Getsuga Tenshou
    public override int MiddlePathUpgrades => 5; // Bankai
    public override int BottomPathUpgrades => 5; // Hollow Mask
}

// ============================================================
// CAMINHO 1 — GETSUGA TENSHOU (ataques à distância em área)
// ============================================================

public class GetsugaSlash : ModUpgrade<IchigoTower>
{
    public override int Tier => 1;
    public override int Path => 1;
    public override int Cost => 350;
    public override string DisplayName => "Lâmina Espiritual";
    public override string Description => "A Zangetsu ganha alcance e passa a atravessar mais bloons.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.range += 8f;
        towerModel.GetWeapon().Rate *= 0.95f;
    }
}

public class GetsugaWave : ModUpgrade<IchigoTower>
{
    public override int Tier => 2;
    public override int Path => 1;
    public override int Cost => 900;
    public override string DisplayName => "Onda Cortante";
    public override string Description => "Cada golpe liberta uma onda de energia espiritual que atinge bloons em linha.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        // Aqui é onde adicionarias um projétil novo (ver GetsugaProjectile mais abaixo)
        // clonado de um projétil perfurante existente, com um sprite de "onda de energia".
        towerModel.range += 5f;
    }
}

public class GetsugaTenshou : ModUpgrade<IchigoTower>
{
    public override int Tier => 3;
    public override int Path => 1;
    public override int Cost => 2200;
    public override string DisplayName => "Getsuga Tenshou";
    public override string Description =>
        "O ataque assinatura do Ichigo: uma onda de energia negra e vermelha que explode " +
        "e causa dano em área a todos os bloons no seu caminho.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.range += 10f;
        // Damage/AoE real deve ser feito via clone de projétil (ex: MOAB Assassin) + explosão,
        // trocando o sprite pela "onda negra" do Getsuga.
    }
}

public class GetsugaTensa : ModUpgrade<IchigoTower>
{
    public override int Tier => 4;
    public override int Path => 1;
    public override int Cost => 6500;
    public override string DisplayName => "Tensa Zangetsu";
    public override string Description => "A lâmina torna-se mais fina e rápida — mais ataques, mais Getsugas.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.GetWeapon().Rate *= 0.6f;
        towerModel.range += 6f;
    }
}

public class GetsugaFinalGetsuga : ModUpgrade<IchigoTower>
{
    public override int Tier => 5;
    public override int Path => 1;
    public override int Cost => 24000;
    public override string DisplayName => "Final Getsuga Tenshou";
    public override string Description =>
        "Sacrifica os poderes do Ichigo num único golpe devastador — dano massivo em área, " +
        "capaz de destruir camadas de MOABs de uma vez. (Estilo Paragon: efeito único.)";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.range += 15f;
        // Ideal para um TowerModel Paragon separado, com um efeito de screen-clear estilo
        // Sun God/Ultraboost — precisa da tua própria lógica em MOD_Buff / eventos on-shoot.
    }
}

// ============================================================
// CAMINHO 2 — BANKAI (upgrades de transformação permanente)
// ============================================================

public class BankaiTraining : ModUpgrade<IchigoTower>
{
    public override int Tier => 1;
    public override int Path => 2;
    public override int Cost => 400;
    public override string DisplayName => "Treino Espiritual";
    public override string Description => "Mais energia espiritual = mais velocidade de ataque.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.GetWeapon().Rate *= 0.9f;
    }
}

public class BankaiShikai : ModUpgrade<IchigoTower>
{
    public override int Tier => 2;
    public override int Path => 2;
    public override int Cost => 1000;
    public override string DisplayName => "Shikai";
    public override string Description => "A Zangetsu liberta-se da forma selada — mais pierce e dano.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(2, 1);
    }
}

public class BankaiActivate : ModUpgrade<IchigoTower>
{
    public override int Tier => 3;
    public override int Path => 2;
    public override int Cost => 3200;
    public override string DisplayName => "Bankai!";
    public override string Description =>
        "\"Bankai!\" — o Ichigo transforma-se: manto preto, olhos amarelos, " +
        "alcance e velocidade de ataque muito maiores.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.range += 20f;
        towerModel.GetWeapon().Rate *= 0.75f;
        // Aqui trocarias o modelo/sprite da torre para a versão "Bankai" (manto preto).
    }
}

public class BankaiHollowfication : ModUpgrade<IchigoTower>
{
    public override int Tier => 4;
    public override int Path => 2;
    public override int Cost => 8000;
    public override string DisplayName => "Bankai Hollowficado";
    public override string Description => "Fusão parcial com o Hollow interior — dano crítico contra grupos grandes de bloons.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(3, 2);
        towerModel.range += 8f;
    }
}

public class BankaiTrueShikai : ModUpgrade<IchigoTower>
{
    public override int Tier => 5;
    public override int Path => 2;
    public override int Cost => 26000;
    public override string DisplayName => "Verdadeiro Shikai";
    public override string Description =>
        "O verdadeiro poder da Zangetsu é revelado. Alcance de mapa inteiro, " +
        "ataques quase instantâneos.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.GetWeapon().Rate *= 0.5f;
        towerModel.range = 9999f; // alcance total do mapa, como o "Sniper: alcance ilimitado"
    }
}

// ============================================================
// CAMINHO 3 — HOLLOW MASK (fúria / dano extra vs bosses)
// ============================================================

public class HollowCracks : ModUpgrade<IchigoTower>
{
    public override int Tier => 1;
    public override int Path => 3;
    public override int Cost => 320;
    public override string DisplayName => "Fissuras Hollow";
    public override string Description => "Pequenas fissuras brancas começam a aparecer — dano ligeiramente maior.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(1, 1);
    }
}

public class HollowInstinct : ModUpgrade<IchigoTower>
{
    public override int Tier => 2;
    public override int Path => 3;
    public override int Cost => 850;
    public override string DisplayName => "Instinto Hollow";
    public override string Description => "Reflexos animalescos — chance de golpe crítico em cada ataque.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(2, 0);
        // Chance de crítico real precisa de um behavior custom (ex: OnAttackModel com RNG),
        // ver exemplos de "critical hit" noutros mods no wiki do BTD6 Mod Helper.
    }
}

public class HollowMask : ModUpgrade<IchigoTower>
{
    public override int Tier => 3;
    public override int Path => 3;
    public override int Cost => 2500;
    public override string DisplayName => "Máscara Hollow";
    public override string Description =>
        "O Ichigo veste a máscara Hollow — dano muito maior contra MOABs e bosses (BFBs, ZOMGs, BADs).";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(2, 2);
        // Dano extra específico vs MOAB-class deve usar towerModel.GetWeapon().Attack.damageType
        // ou um projétil separado só para MOABs, à semelhança da MOAB Assassin.
    }
}

public class HollowFullBring : ModUpgrade<IchigoTower>
{
    public override int Tier => 4;
    public override int Path => 3;
    public override int Cost => 9500;
    public override string DisplayName => "Full Hollowfication";
    public override string Description =>
        "Transformação quase completa em Hollow — dano brutal, mas menos controlo. " +
        "Ataques ficam mais rápidos e imprevisíveis.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(3, 3);
        towerModel.GetWeapon().Rate *= 0.7f;
    }
}

public class HollowVastoLorde : ModUpgrade<IchigoTower>
{
    public override int Tier => 5;
    public override int Path => 3;
    public override int Cost => 28000;
    public override string DisplayName => "Vasto Lorde";
    public override string Description =>
        "O Ichigo perde quase todo o controlo, mas ganha poder devastador — " +
        "dano massivo contra todos os bloons, especialmente MOAB-class e bosses.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.AddPierceAndDamage(5, 5);
        towerModel.GetWeapon().Rate *= 0.55f;
    }
}
