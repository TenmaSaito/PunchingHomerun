using UnityEngine;

public interface IScoreable
{
    /// <summary>
    /// スコアの加算処理
    /// </summary>
    /// <param name="value">加算する値</param>
    void AddScore(float value);
}
