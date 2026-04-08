using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;



public class moleculGeneration : MonoBehaviour
{

    public int numberOfCircles = 4; // Количество кружочков
    public float circleRadius = 1f; // Радиус кружочка
    public float mass = 1f;//масса
    public static GameObject[] Moleculs ;//массив молекул
    public float smoothingRadius = 0f;//сглаживание
    public float spacebetweenCircle = 1f;//расстояие между молеулами в начале
    public Vector2 BoundingBoxSize = new Vector2(0f, 0f);//Размер коробки где находятся молекулы
    public float gravity = 9.8f; // Гравитация

    void Start()
    {
        Moleculs = new GameObject[numberOfCircles];
        GenerateCircles();
        //Создаем объект класса BoxGenerator которому передаем в качестве свойства BoxxSize <- BoundingBox
        GameObject BoxGenerator = new GameObject();
        LinesGenerator linesGenerator = BoxGenerator.AddComponent<LinesGenerator>();
        linesGenerator.BoxSize = BoundingBoxSize;
    }
    // функциф генерирует Объекты - синии кружочки, подключаем к ним физику
    void GenerateCircles()
    {
        Vector3 startPosition;
        int circlePerRow = (int)Mathf.Sqrt(numberOfCircles);
        int circlePerCol = (numberOfCircles - 1) / (circlePerRow - 1);
        float spacing = spacebetweenCircle + circleRadius;

        for (int i = 0; i < numberOfCircles; i++)
        {
            startPosition = new Vector3((i % circlePerRow - circlePerCol / 2f + 0.5f) * spacing, (i / circlePerRow - circlePerCol / 2f + 0.5f) * spacing, 0);

            GameObject circleObject = new GameObject("BlueCircle" + i);


            SpriteRenderer spriteRenderer = circleObject.AddComponent<SpriteRenderer>();


            spriteRenderer.sprite = Resources.Load<Sprite>("Circle");


            spriteRenderer.color = new Color(0f / 255f, 0f / 255f, 205f / 255f);
            circleObject.transform.localScale = new Vector3(circleRadius, circleRadius, 1);

            circleObject.transform.position = startPosition;

            MoleculPhysics moleculdephysic = circleObject.AddComponent<MoleculPhysics>();
            moleculdephysic.Gravity = gravity;
            moleculdephysic.Radius = circleRadius;
            moleculdephysic.BoxSize = BoundingBoxSize;
            moleculdephysic.Position = startPosition;
            moleculdephysic.smoothingRadius = smoothingRadius;
            moleculdephysic.Mass = mass;
            Moleculs[i] = circleObject;
        }
    }

}

//класс поведения молекул
public class MoleculPhysics : MonoBehaviour
{

    public float Gravity { get; set; }//
    public float Radius { get; set; }//радиус молекулы, компонентом которой является конкретный объект класса MoleculPhysic
    public Vector2 BoxSize { get; set; }//размеры коробки, внутри которой прыгают молекулы
    public Vector2 Position { get; set; }//позиция молекулы
    public float Mass {  get; set; }//Масса
    public float smoothingRadius { get; set; }
    Vector2 position;
    Vector2 velocity;// скорость молекулы
    public float energyLoses = 0.91f;// потеря энергии при столкновении со стеной
    Vector2 HalfBoundingBox;//преобразование координат коробки

    static float Function_of_density(float radius, float dst)
    {
        float volue = Mathf.PI * Mathf.Pow(radius, 8) / 4;
        float value = Mathf.Max(0, radius * radius - dst * dst);
        return (value * value * value/volue);
    }
    static float Function_of_density_diff(float radius, float dst)
    {
        if (dst > radius) return 0;
        float f = radius*radius - dst * dst;
        float scale = 24 / (Mathf.PI * Mathf.Pow(radius, 8));
        return (scale * dst * f * f);
    }
    float Density_calculation(GameObject x)
    {
        float density = 0;
        Vector3 Xposition = x.transform.position;

        //Optimize
        foreach (GameObject y in moleculGeneration.Moleculs)
        {
            Vector3 Yposition = y.transform.position;
            float dst = (Xposition - Yposition).magnitude;
            
            float influence = Function_of_density(smoothingRadius, dst);
            density += Mass * influence;
        }

        return (density);
    }
    Vector2 Calculate_gradient()
    {
        Vector2 propertyGradient = Vector2.zero;
        Vector3 Xposition = transform.position;

        for (int i =0; i < moleculGeneration.Moleculs.Length;i++)
        {
            Vector3 Yposition = moleculGeneration.Moleculs[i].transform.position;
            float dst = (Xposition - Yposition).magnitude;
            Vector2 dir = Xposition - Yposition / dst;
            float slope = Function_of_density_diff(smoothingRadius, dst);
            float density = Density_calculation(moleculGeneration.Moleculs[i]);
            propertyGradient += -dir * slope * Mass / density;
        }
        return(propertyGradient);
    }

    private void Start()
    {
        HalfBoundingBox = BoxSize / 2 - Vector2.one * Radius / 2;
        position = Position;
    }

    private void Update()
    {
        velocity.y -= Gravity * Time.deltaTime;
        position += velocity * Time.deltaTime;

        // Проверка на столкновение с коробкой, где находятся молекулы
        HandleCollisionWithBox();

        transform.position = position;
    }

    void HandleCollisionWithBox()
    {
        // Проверка столкновения со стенками коробки
        if (Mathf.Abs(position.x) > HalfBoundingBox.x)
        {
            velocity.x = -velocity.x * energyLoses; // Обработка потери энергии
            // Отклонение шара от стены
            float signX = Mathf.Sign(position.x);
            position.x = signX * HalfBoundingBox.x;
        }

        if (Mathf.Abs(position.y) > HalfBoundingBox.y)
        {
            velocity.y = -velocity.y * energyLoses; // Обработка потери энергии
            // Отклонение шара от стены
            float signY = Mathf.Sign(position.y);
            position.y = signY * HalfBoundingBox.y;
        }
    }
}
//Класс реализующий линии визуализарующие границы коробки
public class LinesGenerator : MonoBehaviour
{
    public Vector2 BoxSize { get; set; }

    private LineRenderer topLine;
    private LineRenderer bottomLine;
    private LineRenderer leftLine;
    private LineRenderer rightLine;

    private void Start()
    {
        topLine = CreateLineRenderer("TopLine");
        bottomLine = CreateLineRenderer("BottomLine");
        leftLine = CreateLineRenderer("LeftLine");
        rightLine = CreateLineRenderer("RightLine");

        SetLineParameters(topLine);
        SetLineParameters(bottomLine);
        SetLineParameters(leftLine);
        SetLineParameters(rightLine);

        SetLinesCoordinates(new Vector2(-BoxSize.x / 2, BoxSize.y / 2), new Vector2(BoxSize.x / 2, BoxSize.y / 2), topLine);
        SetLinesCoordinates(new Vector2(-BoxSize.x / 2, -BoxSize.y / 2), new Vector2(BoxSize.x / 2, -BoxSize.y / 2), bottomLine);
        SetLinesCoordinates(new Vector2(-BoxSize.x / 2, -BoxSize.y / 2), new Vector2(-BoxSize.x / 2, BoxSize.y / 2), leftLine);
        SetLinesCoordinates(new Vector2(BoxSize.x / 2, -BoxSize.y / 2), new Vector2(BoxSize.x / 2, BoxSize.y / 2), rightLine);
    }

    LineRenderer CreateLineRenderer(string lineName)
    {
        GameObject lineObject = new GameObject(lineName);
        LineRenderer lineRenderer = lineObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        return lineRenderer;
    }

    void SetLineParameters(LineRenderer lineRenderer)
    {
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.useWorldSpace = false;
        lineRenderer.startColor = Color.green;
        lineRenderer.endColor = Color.green;
    }

    void SetLinesCoordinates(Vector2 startposition, Vector2 endposition, LineRenderer lineRenderer)
    {
        lineRenderer.SetPosition(0, new Vector3(startposition.x, startposition.y, 0f));
        lineRenderer.SetPosition(1, new Vector3(endposition.x, endposition.y, 0f));
    }
}


