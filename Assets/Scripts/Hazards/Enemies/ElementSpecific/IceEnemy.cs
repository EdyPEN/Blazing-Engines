using UnityEngine;

public class IceEnemy : HazardBase
{
    public GameObject[] OtherIceEnemies = new GameObject[4];
    public bool killed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (trackPlayer)
        {
            for (int i = 0; i < OtherIceEnemies.Length; i++)
            {
                IceEnemy enemy = OtherIceEnemies[i].GetComponent<IceEnemy>();
                enemy.player1Transform = player1Transform;
                enemy.player1Fuel = player1Fuel;

            }
        }
    }

    // Update is called once per frame
    new void Update()
    {
        base.Update();
    }

    protected override void Attack()
    {
        base.Attack();
    }

    public override void DeathAction(bool killedByWeakness)
    {
        if (killed) return;

        base.DeathAction(killedByWeakness);

        killed = true;

        if (killedByWeakness)

        for (int i = 0; i < OtherIceEnemies.Length; i++)
        {
            if (OtherIceEnemies[i] != null)
            {

            }

        }
    }
}
