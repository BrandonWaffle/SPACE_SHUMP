using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_3 : Enemy
{
    [Header("Enemy_3 Inscribed Fields")]
    public float lifeTime = 5;
    public Vector2 midpointYRange = new Vector2(1.5f, 3);
    [Tooltip("If true, the Bezier points and paths are drawn in the Scene pane.")]
    public bool drawDebugInfo = true;
    [Header("Enemy_3 Private Fields")]
    [SerializeField]
    private Vector3[] points;
    [SerializeField]
    private float birthTime;
    // Start is called before the first frame update
    void Start()
    {

        // Initialize points
        points = new Vector3[3];

        // The starting position has already been set by Main.SpawnEnemy()
        points[0] = pos;

        // Set xMin and xMax like Main.SpawnEnemy() does
        float xMin = -bndCheck.camWidth + bndCheck.radius;
        float xMax = bndCheck.camWidth - bndCheck.radius;

        // Pick a random middle position in the bottom half of the screen
        points[1] = Vector3.zero;
        points[1].x = Random.Range(xMin, xMax);
        points[1].y = Random.Range(midpointYRange[0], midpointYRange[1]);

        // Pick a random final position above the top of the screen
        points[2] = Vector3.zero;
        points[2].x = Random.Range(xMin, xMax);
        points[2].y = pos.y;

        // Set the birthTime to now
        birthTime = Time.time;

        if (drawDebugInfo) DrawDebug();
    }
    public override void Move()
    {

        // Bezier curves work based on u between 0 & 1
        float u = (Time.time - birthTime) / lifeTime;

        if (u > 1)
        {
            Destroy(this.gameObject);
            return;
        }

        transform.rotation = Quaternion.Euler(u * 180, 0, 0);
        u = u - 0.1f * Mathf.Sin(u * Mathf.PI * 2);
        // Interpolate the 3 Bezier points
        pos = Utils.Bezier(u, points);
    }

    void DrawDebug()
    {

        // Draw the three points of the Bezier curve
        Debug.DrawLine(points[0], points[1], Color.cyan, lifeTime);
        Debug.DrawLine(points[1], points[2], Color.yellow, lifeTime);

        // Draw the Bezier curve
        float numSections = 20; // number of line segments to represent the curve
        Vector3 prevPoint = points[0];
        Color col;
        Vector3 pt;

        for (int i = 1; i <= numSections; i++)
        {
            float u = i / numSections;
            pt = Utils.Bezier(u, points);
            col = Color.Lerp(Color.cyan, Color.yellow, u);
            Debug.DrawLine(prevPoint, pt, col, lifeTime);
            prevPoint = pt;

        }
    }



}
