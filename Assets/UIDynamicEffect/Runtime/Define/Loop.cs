

namespace UIDynamicEffect.Runtime
{
    public enum LoopMode
    {
        None = 1,
        Loop = 2,
        Pingpong = 3,
        Passive = 4,    // 被动循环,自身没有循环效果.如:Member不循环但Behaviour有循环,此时Member为被动循环.只在部分地方自动触发
    }
}