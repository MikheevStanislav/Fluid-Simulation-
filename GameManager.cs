using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int numberOfCircles = 4;//число
    public float particleRadius = 1f;//радус частиц
    public float mass = 1f;//масса
    public GameObject[] Molecules;//массив молекул
    public Vector2 []MoleculesPositions;//массив координат молекул. Требуется для парралельного вычесления плотности в точках молекул, так как Юнити не дает возможности побочным потока исполнять transform.position
    public float smoothingRadius = 0f;//радиус размытия
    public float spacebetweenCircle = 1f;//Расстояние меежду частицами
    public Vector2 BoundingBoxSize = new Vector2(10f, 10f);//Размеры коробки
    public float gravity = 9.8f;//Гравитация
    public float energyLoses = 0.91f;// потеря энергии при столкновении со стеной
    public float targetdencity;
    public float pressureMultiplier;
    public float[] densities;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }

        Molecules = new GameObject[numberOfCircles]; // Инициализация массива
        densities = new float[numberOfCircles];//Инициализация плотностей
        MoleculesPositions = new Vector2[numberOfCircles];
    }
}
