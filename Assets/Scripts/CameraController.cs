using DG.Tweening;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float MaxXFromCenter = 3;
    public float MaxYFromCenter = 3;
    public AnimationCurve easeCurve;

    public float MaxSpeed = 24;

    Vector3 startPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPos = this.transform.position;
    }

    void MoveCamOnMouse()
    {
        Vector2 mouse = Input.mousePosition;

        // Get mouse position normalised to (-1, 1)
        float normalisedX = (mouse.x) / Screen.width * 2 - 1;
        float normalisedY = (mouse.y) / Screen.height * 2 - 1;

        // transform to the curve's position for non-linear movement
        float sampledX = easeCurve.Evaluate(Mathf.Abs(normalisedX)) * Mathf.Sign(normalisedX);
        float sampledY = easeCurve.Evaluate(Mathf.Abs(normalisedY)) * Mathf.Sign(normalisedY);

        Vector2 newPos = new Vector3(MaxXFromCenter * sampledX, MaxYFromCenter * sampledY, this.transform.position.z);

        float percentMoveX = 1 / Mathf.Abs(normalisedX) * MaxSpeed * Time.deltaTime;
        float percentMoveY = 1 / Mathf.Abs(normalisedY) * MaxSpeed * Time.deltaTime;

        Vector3 lerped = new Vector3(Mathf.MoveTowards(transform.position.x, newPos.x, percentMoveX), Mathf.MoveTowards(transform.position.y, newPos.y, percentMoveY), this.transform.position.z);
        Camera.main.transform.position = lerped;
    }

    void MoveCamToPosition(Vector3 pos)
    {
        this.transform.position = Vector3.MoveTowards(this.transform.position, pos, 3 * Time.unscaledDeltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameController.GameState == GameController.State.Wave)
            MoveCamOnMouse();
        else
        {
            MoveCamToPosition(startPos);
        }
    }
}
