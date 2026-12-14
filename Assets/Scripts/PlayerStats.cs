using UnityEngine;
public class PlayerStats : MonoBehaviour {
    public const int MaxHealth=500; [SerializeField] int health=MaxHealth; [SerializeField,Range(0,7)] int wantedStars;
    public int Health=>health; public int HealthLevel=>Mathf.Clamp(Mathf.CeilToInt(health/50f),0,10); public int WantedStars=>wantedStars;
    public void Damage(int n){health=Mathf.Clamp(health-Mathf.Abs(n),0,MaxHealth);} public void Heal(int n){health=Mathf.Clamp(health+Mathf.Abs(n),0,MaxHealth);}
    public void AddWantedStar(){wantedStars=Mathf.Clamp(wantedStars+1,0,7);} public void ReduceWantedStar(){wantedStars=Mathf.Clamp(wantedStars-1,0,7);}
}
