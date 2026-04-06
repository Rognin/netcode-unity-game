namespace Shooting
{
    public interface IDamageable
    {
        void OnHit(int damage, ulong playerId);
        
        void OnDeath(ulong playerId);
    }
}