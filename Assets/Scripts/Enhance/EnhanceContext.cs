public class EnhanceContext
{
    public PlayerController PlayerController;
    public PlayerData PlayerData;
    
    public WeaponController WeaponController;
    public WeaponData WeaponData;

    public ProjectileData ProjectileData;

    public EnhanceContext(PlayerController player, PlayerData playerData, WeaponController weapon, WeaponData weaponData,  ProjectileData projectileData)
    {
        PlayerController = player;
        PlayerData = playerData;
        WeaponController = weapon;
        WeaponData = weaponData;
        ProjectileData = projectileData;
    }
}
