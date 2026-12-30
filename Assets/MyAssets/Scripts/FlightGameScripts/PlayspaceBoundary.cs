using UnityEngine;

// Drives the playspace boundary shader (CCFC/Environment/Playspace Boundary).
//
// Setup:
//  1. Create a Cube, name it "PlayspaceBoundary", and give it a material using the shader above.
//  2. Add this component to any object (the cube itself works) and assign:
//       - Aircraft: the player aircraft transform
//       - Boundary Renderer: the cube's MeshRenderer
//  3. Set Map Centre and Playspace Size. The cube is positioned and scaled from these.
//
// Behaviour:
//  - The distance from the aircraft to the nearest face of the box is measured on X and Z,
//    and on Y as well when Include Floor And Ceiling is ticked. That flag also tells the
//    shader whether to draw the top and bottom faces.
//  - Once that distance is below Reveal Distance, the sphere (radius = Reveal Distance,
//    centred on the aircraft) starts to show. The walls appear only inside it.
//  - The cube's renderer is disabled when the aircraft is far from every wall.

[ExecuteInEditMode]
public class PlayspaceBoundary : MonoBehaviour
{
    [Header("Playspace")]
    public Transform aircraft;
    public Vector3 mapCentre = Vector3.zero;
    public Vector3 playspaceSize = new Vector3(300f, 250f, 300f);

    [Header("Reveal")]
    [Tooltip("Sphere radius, and the distance from a wall at which the boundary starts to show.")]
    public float revealDistance = 40f;
    [Tooltip("Width of the soft band at the sphere's edge.")]
    public float edgeFeather = 8f;
    [Tooltip("Reveal and draw the top and bottom of the box as well as the side walls.")]
    public bool includeFloorAndCeiling = true;

    [Header("Renderer")]
    public Renderer boundaryRenderer;

    static readonly int AircraftPosId      = Shader.PropertyToID("_BoundaryAircraftPos");
    static readonly int RevealRadiusId     = Shader.PropertyToID("_BoundaryRevealRadius");
    static readonly int EdgeWidthId        = Shader.PropertyToID("_BoundaryEdgeWidth");
    static readonly int RevealStrengthId   = Shader.PropertyToID("_BoundaryRevealStrength");
    static readonly int WallsOnlyId        = Shader.PropertyToID("_BoundaryWallsOnly");

    void Awake()
    {
        ApplyBoxTransform();
    }

    void OnValidate()
    {
        ApplyBoxTransform();
    }

    void ApplyBoxTransform()
    {
        if (boundaryRenderer == null) return;
        Transform t = boundaryRenderer.transform;
        t.position = mapCentre;
        t.localScale = playspaceSize;
    }

    void LateUpdate()
    {
        if (aircraft == null) return;

        Vector3 p = aircraft.position;
        Vector3 offset = p - mapCentre;
        Vector3 half = playspaceSize * 0.5f;

        // Distance to the nearest face of the box. Negative if the aircraft has left the box.
        float wallDistance = Mathf.Min(half.x - Mathf.Abs(offset.x), half.z - Mathf.Abs(offset.z));
        if (includeFloorAndCeiling)
        {
            wallDistance = Mathf.Min(wallDistance, half.y - Mathf.Abs(offset.y));
        }

        // 0 when the aircraft is at or beyond the reveal distance, 1 when it is at the wall
        // Mathf.SmoothStep(from, to, t) clamps t to 0..1 and returns a value between from and to,
        // so the distance has to be normalised first. Passing wallDistance in directly gave
        // strength = 1 - revealDistance (negative) anywhere more than 1 unit inside the box.
        float t = Mathf.Clamp01(wallDistance / Mathf.Max(revealDistance, 0.001f));
        float strength = 1f - Mathf.SmoothStep(0f, 1f, t);

        Shader.SetGlobalVector(AircraftPosId, new Vector4(p.x, p.y, p.z, 0f));
        Shader.SetGlobalFloat(RevealRadiusId, revealDistance);
        Shader.SetGlobalFloat(EdgeWidthId, edgeFeather);
        Shader.SetGlobalFloat(RevealStrengthId, strength);
        Shader.SetGlobalFloat(WallsOnlyId, includeFloorAndCeiling ? 0f : 1f);

        if (boundaryRenderer != null)
        {
            boundaryRenderer.enabled = strength > 0.001f;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.6f);
        Gizmos.DrawWireCube(mapCentre, playspaceSize);
        if (aircraft != null)
        {
            Gizmos.color = new Color(1f, 1f, 1f, 0.4f);
            Gizmos.DrawWireSphere(aircraft.position, revealDistance);
        }
    }
}
