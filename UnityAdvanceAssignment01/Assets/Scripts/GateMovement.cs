using UnityEngine;
using  System.Collections;
using UnityEngine.Serialization;

public class GateMovement : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float pauseSeconds = 1.5f;
    [FormerlySerializedAs("yTopPos")] [SerializeField] private float startPos;
    [FormerlySerializedAs("yBottomPos")] [SerializeField] private float endPos;
     private const string gateTag = "Gate" ;
     private const string doorTag = "Door";

    IEnumerator Start()
    {
        while (true)
        {
            if (CompareTag(gateTag))
            {
                yield return MoveToY(endPos);
                yield return new WaitForSeconds(pauseSeconds);

                yield return MoveToY(startPos);
                yield return new WaitForSeconds(pauseSeconds);
            }
            else if (CompareTag(doorTag))
            {
                yield return MoveToX(endPos);
                yield return new WaitForSeconds(pauseSeconds);

                yield return MoveToX(startPos);
                yield return new WaitForSeconds(pauseSeconds);
            }
        }
    }

    IEnumerator MoveToY(float targetY)
    {
        while (Mathf.Abs(transform.position.y - targetY) > 0.01f)
        {
            Vector3 position = transform.position;
            position.y = Mathf.MoveTowards(position.y, targetY, speed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }
        Vector3 finalPosition = transform.position;
        finalPosition.y = targetY;
        transform.position = finalPosition;
    }
    IEnumerator MoveToX(float targetX)
    {
        while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, targetX, speed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }

        Vector3 finalPosition = transform.position;
        finalPosition.x = targetX;
        transform.position = finalPosition;
        /*while (Mathf.Abs(transform.position.x - targetX) > 0.01f)
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, targetX, speed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }
        Vector3 finalPosition = transform.position;
        finalPosition.x = targetX;
        transform.position = finalPosition;*/
    }
}
