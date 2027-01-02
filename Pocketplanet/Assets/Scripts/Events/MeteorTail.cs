using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public sealed class MeteorTail : MonoBehaviour
{
	const float FramesPerSecond = 12f;

	[SerializeField] Sprite[] frames;
	Rigidbody2D body;
	SpriteRenderer rock;
	SpriteRenderer flame;

	void Awake()
	{
		body = GetComponent<Rigidbody2D>();
		rock = GetComponent<SpriteRenderer>();
	}

	void LateUpdate()
	{
		if (!rock.enabled || body.linearVelocity.sqrMagnitude < .01f)
		{
			if (flame != null)
				flame.enabled = false;
			return;
		}

		if (flame == null)
			CreateFlame();
		flame.enabled = true;
		flame.sprite = frames[Mathf.FloorToInt(Time.time * FramesPerSecond) % frames.Length];
		flame.transform.SetPositionAndRotation(transform.position,
			Quaternion.LookRotation(Vector3.forward, -body.linearVelocity));
		flame.transform.localScale = transform.lossyScale;
	}

	void CreateFlame()
	{
		// Keep the plume outside the spinning rock's selection bounds.
		flame = new GameObject("Meteor tail").AddComponent<SpriteRenderer>();
		flame.gameObject.layer = gameObject.layer;
		flame.sortingLayerID = rock.sortingLayerID;
		flame.sortingOrder = rock.sortingOrder - 1;
	}

	void OnDisable()
	{
		if (flame != null)
			Destroy(flame.gameObject);
	}
}
