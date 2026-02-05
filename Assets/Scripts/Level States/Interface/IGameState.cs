public interface IGameState
{
    void Enter();   // 用于初始化当前关卡状态

    void Execute(); // 在关卡的Update()中被调用

    void Exit();    // 用于结束当前关卡状态

    void NextState();   // 用于加载下一个关卡状态
}
