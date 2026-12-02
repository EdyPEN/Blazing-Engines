using UnityEngine;

public class IceEnemy : HazardBase
{
    public GameObject[] IceMinion = new GameObject[4];
    public bool killed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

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

    public override void DeathAction()
    {
        if (killed) return;

        base.DeathAction();

        killed = true;

        for (int i = 0; i < IceMinion.Length; i++)
        {
            if (IceMinion[i] != null)
            {

            }

        }
    }
}
