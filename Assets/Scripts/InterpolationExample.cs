using UnityEngine;

public class InterpolationExample : MonoBehaviour
{
	[SerializeField] Vector3 targetPosition;
	[SerializeField] float progressValue;
	[SerializeField] Transform controlledTransform;
	[SerializeField] bool doVerticalMotion;
	[SerializeField] AnimationCurve verticalMotion;
	void Update()
	{
		controlledTransform.position = Vector3.Lerp(transform.position, targetPosition, progressValue);

		progressValue += Time.deltaTime;

		if (progressValue >= 1f)
			progressValue = 0f;

		if (doVerticalMotion)
		{
			Vector3 verticalOffset = new Vector3(0f, verticalMotion.Evaluate(progressValue), 0f);
			controlledTransform.position += verticalOffset;
		}

	}
	void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blueViolet;
		Gizmos.DrawWireSphere(targetPosition, .5f);
	}
}
