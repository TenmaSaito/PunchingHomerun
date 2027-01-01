using UnityEngine;

public interface IPunchable
{
    /// <summary>
    /// 吹っ飛ばされる力を加えます
    /// </summary>
    /// <param name="force">吹っ飛ばされる力</param>
    /// <param name="gameObject">自身を吹っ飛ばしたオブジェクト</param>
    public void AddForce(Vector3 force, GameObject gameObject);
}
