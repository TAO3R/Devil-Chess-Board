using System.Collections;
using UnityEditor;
using UnityEngine;

public class MoveState : MonoBehaviour, IGameState
{
    [SerializeField]private static bool angelStartFirst = true;
    public static bool AngelStartFirst { get => angelStartFirst; set => angelStartFirst = value; }

    private int peopleMoving, peopleTeleporting, peopleArriving;
    private float moveDuration, fadeDuration;

    public int PeopleMoving
    {
        get { return this.peopleMoving; }
        set { this.peopleMoving = value; }
    }
    public int PeopleTeleporitng
    {
        get { return this.peopleTeleporting; }
        set { this.peopleTeleporting = value; }
    }
    public int PeopleArriving
    {
        get { return this.peopleArriving; }
        set { this.peopleArriving = value; }
    }

    public void Enter()
    {
        Debug.Log("进入“移动”阶段");

        // 对阶段进行初始化
        peopleMoving = 0;
        PeopleTeleporitng = 0;
        peopleArriving = 0;
        moveDuration = 1f;
        fadeDuration = 1f;

        Dice angelDiceScript = GameStateManager._instance.DiceManager.GetChild(0).GetComponent<Dice>();
        Dice demonDiceScript = GameStateManager._instance.DiceManager.GetChild(1).GetComponent<Dice>();

        if (angelStartFirst)
        {
            StartCoroutine(ExecuteTwoMove(angelDiceScript.Faces[angelDiceScript.FaceObtained], demonDiceScript.Faces[demonDiceScript.FaceObtained]));
        }
        else
        {
            StartCoroutine(ExecuteTwoMove(demonDiceScript.Faces[demonDiceScript.FaceObtained], angelDiceScript.Faces[angelDiceScript.FaceObtained]));
        }
    }

    public void Execute()
    {
        throw new System.NotImplementedException();
    }

    public void Exit()
    {
        Debug.Log("退出“移动”阶段");
    }

    public void NextState()
    {
        GameStateManager._instance.SetState(new EndTurnState());
    }

    private void ExecuteSynchronousMove(moves _moveType)    // 执行一次移动
    {
        Person personScript;
        foreach (GameObject person in GameStateManager._instance.People)
        {
            personScript = person.GetComponent<Person>();
            StartCoroutine(personScript.Move(personScript.AttemptSynchronousMove(personScript.CurrentGrid, _moveType), moveDuration));
        }
    }

    private void DetectPortal()
    {
        foreach (GameObject person in GameStateManager._instance.People)
        {
            StartCoroutine(person.GetComponent<Person>().Teleport(fadeDuration));
        }
    }

    private void DetectDestination()
    {
        foreach (GameObject person in GameStateManager._instance.People)
        {
            StartCoroutine(person.GetComponent<Person>().ArriveAtDestination(fadeDuration));
        }
    }

    private IEnumerator ExecuteTwoMove(moves _moveOne, moves _moveTwo)
    {
        SkillManager._instance.TakeEffectInBeforeMove();
        // 初次移动
        ExecuteSynchronousMove(_moveOne);
        while (PeopleMoving > 0)
        {
            yield return null;
        }

        // 传送门检测
        DetectPortal();
        while (PeopleTeleporitng > 0)
        {
            yield return null;
        }

        // 终点检测
        DetectDestination();
        while (peopleArriving > 0)
        {
            yield return null;
        }

        // 第二次移动
        ExecuteSynchronousMove(_moveTwo);
        while (PeopleMoving > 0)
        {
            yield return null;
        }

        // 传送门检测
        DetectPortal();
        while (PeopleTeleporitng > 0)
        {
            yield return null;
        }

        // 终点检测
        DetectDestination();
        while (peopleArriving > 0)
        {
            yield return null;
        }

        // 恶魔1技能（如有
        SkillManager._instance.TakeEffectInAfterMove();

        NextState();

    }
}
