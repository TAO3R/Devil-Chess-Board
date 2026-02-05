using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public enum moves { up, down, left, right, idle, invalid}

public class Dice : MonoBehaviour
{
    [SerializeField] private moves[] faces; // 记录每个面存储的行动类型
    public moves[] Faces
    {
        get { return this.faces; }
        set { this.faces = value; }
    }
    [SerializeField] private int faceObtained;
    public int FaceObtained
    {
        get { return this.faceObtained; }
        set { this.faceObtained = value; }
    }

    // Start is called before the first frame update
    void Start()
    {
        // 初始化骰子
        DiceInitialization();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DiceInitialization()    // 初始化骰子6个面为invalid，骰子结果为-1（未抛出）
    {
        faces = Enumerable.Repeat(moves.invalid, 6).ToArray();
        FaceObtained = -1;
    }

    public bool IsValidDice()
    {
        for (int i = 0; i < faces.Length; i++)
        {
            if (faces[i] == moves.invalid)
                return false;
        }

        return true;
    }
    //删去天使第5、6骰面
    public void deleteDiceLastTwoFace()
    {
        Array.Resize(ref faces, faces.Length - 2);
        //TODO 返回原本在第5、6骰面的移动操作
        //TODO 禁止对第5、6骰面进行操作
    } 
}
