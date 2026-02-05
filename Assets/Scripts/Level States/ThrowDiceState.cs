using Unity.Properties;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class ThrowDiceState : MonoBehaviour, IGameState
{
    private Dice angelDice;
    private Dice demonDice;

    //骰子结果
    [SerializeField] private static moves angelDiceResult;
    public static moves AngelDiceResult { get => angelDiceResult; set => angelDiceResult = value; }
    [SerializeField] private static moves demonDiceResult;
    public static moves DemonDiceResult { get => demonDiceResult; set => demonDiceResult = value; } 
    //骰子结果的下标
    [SerializeField] private static int angelResultIndex;
    public static int AngelResultIndex { get => angelResultIndex; set => angelResultIndex = value; }
    [SerializeField] private static int demonResultIndex;
    public static int DemonResultIndex { get => demonResultIndex; set => demonResultIndex = value; }

    public int diceMovingCount;


    public void Enter()
    {
        Debug.Log("进入“投骰子”阶段");
        /*angelDice = GameObject.Find("Dice Manager/Angel Dice").transform.GetComponent<Dice>();
        SkillManager._instance.TakeEffectInAngelDiceResult();
        demonDice = GameObject.Find("Dice Manager/Demon Dice").transform.GetComponent<Dice>();
        SkillManager._instance.TakeEffectInDemonDiceResult();*/

        // 扔出骰子
        ThrowTwoDices();

        diceMovingCount = 2;
    }

    public void Execute()
    {
        // angelDiceResult = ThrowAngelDiceResult();
        // demonDiceResult = ThrowDemonDiceResult();

        if (diceMovingCount == 0)
        {
            NextState();
        }
    }

    public void Exit()
    {
        Debug.Log("退出“投骰子”阶段");
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new JudgeSkill3State());
    }

    private moves ThrowAngelDiceResult()
    {
        angelResultIndex = Random.Range(0, angelDice.Faces.Length);
        angelDiceResult = angelDice.Faces[angelResultIndex];
        Debug.Log("天使骰子的结果是" + angelResultIndex + angelDiceResult);
        return angelDiceResult;
    }

    private moves ThrowDemonDiceResult()
    {
        demonResultIndex = Random.Range(0, demonDice.Faces.Length);
        DemonDiceResult = demonDice.Faces[demonResultIndex];
        Debug.Log("恶魔骰子的结果是" + demonResultIndex + DemonDiceResult);
        return DemonDiceResult;
    }

    private void CraftAngelDice(GameObject _dice)
    {
        if (SkillManager._instance.angelSkill2WasUsed)
        {
            for (int i = 0; i <= 3; i++)
            {
                // Assign Sprite
                for (int j = 0; j <= 2; j++)
                {
                    _dice.transform.GetChild(i).GetChild(j).GetComponent<SpriteRenderer>().sprite
                        = GameStateManager._instance.MoveTypeSprites[(int)GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>().Faces[i]];
                }

                // Assign Move Type
                _dice.transform.GetChild(i).GetComponent<FourSideDiceCld>().MoveType
                    = GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>().Faces[i];
            }
        }
        else
        {
            for (int i = 0; i <= 5; i++)
            {
                // Assign Sprite
                _dice.transform.GetChild(i).GetChild(0).GetComponent<SpriteRenderer>().sprite
                    = GameStateManager._instance.MoveTypeSprites[(int)GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>().Faces[i]];

                // Assign Move type
                _dice.transform.GetChild(i).GetChild(1).GetComponent<DiceFace>().MoveType
                    = GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>().Faces[i];
            }
        }
    }

    private void CraftDemonDice(GameObject _dice)
    {
        for (int i = 0; i <= 5; i++)
        {
            // Assign Sprite
            _dice.transform.GetChild(i).GetChild(0).GetComponent<SpriteRenderer>().sprite
                = GameStateManager._instance.MoveTypeSprites[(int)GameStateManager._instance.DiceManager.GetChild(1).GetComponent<Dice>().Faces[i]];
            
            // Assign Move type
            _dice.transform.GetChild(i).GetChild(1).GetComponent<DiceFace>().MoveType
                = GameStateManager._instance.DiceManager.GetChild(1).GetComponent<Dice>().Faces[i];
        }
    }

    private void ThrowTwoDices()
    {
        GameObject angelDice, demonDice;
        if (SkillManager._instance.angelSkill2WasUsed)
        {
            angelDice = GameObject.Instantiate(GameStateManager._instance.FourSidedDice, GameStateManager._instance.AngelDiceSpawnPos, Quaternion.identity);
            angelDice.GetComponent<FourSidedDice>().logicDice = GameStateManager._instance.DiceManager.transform.GetChild(0).gameObject;
        }
        else
        {
            angelDice = GameObject.Instantiate(GameStateManager._instance.SixSidedDice, GameStateManager._instance.AngelDiceSpawnPos, Quaternion.identity);
            angelDice.GetComponent<Dice3D>().logicDice = GameStateManager._instance.DiceManager.transform.GetChild(0).gameObject;
        }
        demonDice = GameObject.Instantiate(GameStateManager._instance.SixSidedDice, GameStateManager._instance.AngelDiceSpawnPos, Quaternion.identity);
        demonDice.GetComponent<Dice3D>().logicDice = GameStateManager._instance.DiceManager.transform.GetChild(1).gameObject;

        angelDice.GetComponent<MeshRenderer>().materials[0] = GameStateManager._instance.AngelDiceMat;
        demonDice.GetComponent<MeshRenderer>().materials[0] = GameStateManager._instance.DemonDiceMat;

        CraftAngelDice(angelDice);
        CraftDemonDice(demonDice);

        // 扔
        Vector3 forceDirAngel = new Vector3(Random.Range(0.7f, 1f), Random.Range(0.7f, 0.8f), Random.Range(0f, 0.5f));
        angelDice.GetComponent<Rigidbody>().AddForce(forceDirAngel * Random.Range(10f, 15f), ForceMode.Impulse);
        angelDice.GetComponent<Rigidbody>().AddTorque(transform.right * Random.Range(-6f, -3f), ForceMode.Impulse);
        angelDice.GetComponent<Rigidbody>().AddTorque(transform.up * Random.Range(-6f, 6f), ForceMode.Impulse);

        Vector3 forceDirDemon = new Vector3(Random.Range(-1f, -0.7f), Random.Range(-0.8f, -0.7f), Random.Range(-0.5f, 0f));
        demonDice.GetComponent<Rigidbody>().AddForce(forceDirAngel * Random.Range(10f, 15f), ForceMode.Impulse);
        demonDice.GetComponent<Rigidbody>().AddTorque(transform.right * Random.Range(3f, 6f), ForceMode.Impulse);
        demonDice.GetComponent<Rigidbody>().AddTorque(transform.up * Random.Range(-6f, 6f), ForceMode.Impulse);
    }
}
