using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoundsCheck))]
public class PowerUp : MonoBehaviour {

    [Header("Inscribed")]
    [Tooltip("x holds a min value and y a max value for a Random.Range() call.")]
    public Vector2 rotMinMax = new Vector2(15, 90);
    [Tooltip("x holds a min value and y a max value for a Random.Range() call.")]
    public Vector2 driftMinMax = new Vector2(.25f, 2);
    public float lifeTime = 10;
    public float fadeTime = 4;

    [Header("Dynamic")]

    public eWeaponType type;
    public GameObject cube;
    public TextMesh letter;
    public Vector3 rotPerSecond;
    public float birthTime;

    private Rigidbody rigid;
    private BoundsCheck bndCheck;
    private Material cubeMat;

    void Awake() {

        // Find the Cube reference (there's only a single child)
        cube = transform.GetChild(0).gameObject;

        // Find the TextMesh and other components
        letter = GetComponent<TextMesh>();
        rigid = GetComponent<Rigidbody>();
        bndCheck = GetComponent<BoundsCheck>();
        cubeMat = cube.GetComponent<Renderer>().material;

        // Set a random velocity
        Vector3 vel = Random.onUnitSphere;
        vel.z = 0;
        vel.Normalize();

        vel *= Random.Range(driftMinMax.x, driftMinMax.y);
        rigid.velocity = vel;

        // Set the rotation of this PowerUp GameObject to R:[0,0,0]
        transform.rotation = Quaternion.identity;

        // Randomize rotPerSecond for PowerCube using rotMinMax x & y
        rotPerSecond = new Vector3(
            Random.Range(rotMinMax[0], rotMinMax[1]),
            Random.Range(rotMinMax[0], rotMinMax[1]),
            Random.Range(rotMinMax[0], rotMinMax[1])
        );

        birthTime = Time.time;
    }

    void Update() {

        cube.transform.rotation = Quaternion.Euler(rotPerSecond * Time.time);

        // Fade out the PowerUp over time
        float u = (Time.time - (birthTime + lifeTime)) / fadeTime;

        // Given the default values, a PowerUp will exist for 10 seconds
        // and then fade out over 4 seconds.
        if (u >= 1) {
            Destroy(this.gameObject);
            return;
        }

        // If u>0, decrease the opacity (i.e., alpha) of the PowerCube & Letter
        if (u > 0) {
            Color c = cubeMat.color;
            c.a = 1f - u;
            cubeMat.color = c;

            // Fade the Letter too, just not as much
            c = letter.color;
            c.a = 1f - (u * 0.5f);
            letter.color = c;
        }

        // If the PowerUp has drifted entirely off screen, destroy it
        if (!bndCheck.isOnScreen) {
            Destroy(gameObject);
        }
    }

    public eWeaponType _type {
        get { return _type; }
        set { SetType(value); }
    }

    public void SetType(eWeaponType wt) {

        // Grab the WeaponDefinition from Main
        WeaponDefinition def = Main.GET_WEAPON_DEFINITION(wt);

        cubeMat.color = def.powerUpColor;
        letter.text = def.letter;

        type = wt;
    }

   
    public void AbsorbedBy(GameObject target) {
        Destroy(this.gameObject);
    }
}
