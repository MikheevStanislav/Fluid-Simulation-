using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ParticlesPhysic : MonoBehaviour
{
    public Vector2 Position { get; set; }
    public int Index {  get; set; }
    public Vector2 HalfBoundingBox;
    public Vector2 position;
    public Vector2 velocity;
    void Start()
    {
        position = Position; 
        velocity = Vector2.zero;
        HalfBoundingBox = GameManager.Instance.BoundingBoxSize / 2 - Vector2.one * GameManager.Instance.particleRadius / 2;
    }
    
    // Update is called once per frame
    void Update()
    {
        velocity.y -= GameManager.Instance.gravity * Time.deltaTime;
        
        position += velocity * Time.deltaTime;
        Math.UpdateDensities();
        // Проверка на столкновение с коробкой, где находятся молекулы
        HandleCollisionWithBox();

        transform.position = position;
        GameManager.Instance.MoleculesPositions[Index] = position;
        
    }
    public void HandleCollisionWithBox()
    {
        // Проверка столкновения со стенками коробки
        if (Mathf.Abs(position.x) > HalfBoundingBox.x)
        {
            velocity.x = -velocity.x * GameManager.Instance.energyLoses; // Обработка потери энергии
            // Отклонение шара от стены
            float signX = Mathf.Sign(position.x);
            position.x = signX * HalfBoundingBox.x;
        }

        if (Mathf.Abs(position.y) > HalfBoundingBox.y)
        {
            velocity.y = -velocity.y * GameManager.Instance.energyLoses; // Обработка потери энергии
            // Отклонение шара от стены
            float signY = Mathf.Sign(position.y);
            position.y = signY * HalfBoundingBox.y;
        }
    }

}
