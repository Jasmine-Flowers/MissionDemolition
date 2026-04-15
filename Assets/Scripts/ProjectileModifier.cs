using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ProjectileModifier : MonoBehaviour
{
    private Rigidbody rb;
    private bool hasSplit = false;
    private bool timerActive = false;
    private bool isReverseGravity = false; 
    
    // Medium mode settings
    public float mediumStartScale = 0.7f;
    public float splitDamageReduction = 0.5f;
    
    // Hard mode settings
    public float hardDestructTime = 2f;
    public float hardCollisionForceReduction = 0.6f;
    public float reverseGravityForce = 20f;  
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    void FixedUpdate()
    {
        //  Apply reverse gravity every physics frame if in hard mode
        if (isReverseGravity)
        {
            // Apply constant upward force (replaces normal gravity)
            rb.AddForce(Vector3.up * reverseGravityForce, ForceMode.Force);
        }
    }
    
    public void ApplyDifficulty(DifficultyManager.Difficulty difficulty)
    {
        switch (difficulty)
        {
            case DifficultyManager.Difficulty.Easy:
                ApplyEasy();
                break;
            case DifficultyManager.Difficulty.Medium:
                ApplyMedium();
                break;
            case DifficultyManager.Difficulty.Hard:
                ApplyHard();
                break;
        }
    }
    
    void ApplyEasy()
    {
        transform.localScale = Vector3.one * 2f;
        Debug.Log("Easy Mode: 2x projectile");
    }
    
    void ApplyMedium()
    {
        transform.localScale = Vector3.one * mediumStartScale;
        Debug.Log("Medium Mode: Smaller start, will split on impact");
    }
    
    void ApplyHard()
    {
        // Turn OFF normal gravity
        rb.useGravity = false;
        
        // Enable reverse gravity (applied in FixedUpdate)
        isReverseGravity = true;
        
        Debug.Log("Hard Mode: Reverse gravity via constant upward force + timer");
    }
    
    public void OnProjectileLaunched()
    {
        if (DifficultyManager.currentDifficulty == DifficultyManager.Difficulty.Hard)
        {
            timerActive = true;
            Invoke("SelfDestruct", hardDestructTime);
            Debug.Log("Hard Mode timer started - " + hardDestructTime + " seconds to hit or die");
        }
    }
    
    void SelfDestruct()
    {
        if (timerActive)
        {
            Debug.Log("Hard Mode: Projectile self-destructed (no hit)");
            Destroy(gameObject);
        }
    }
    
    void OnCollisionEnter(Collision collision)
    {
        // Hard mode: cancel timer on hit
        if (timerActive)
        {
            timerActive = false;
            CancelInvoke("SelfDestruct");
            
            // Reduced force on collision (simulates smaller blast radius)
            if (rb != null && collision.relativeVelocity.magnitude > 0)
            {
                foreach (ContactPoint contact in collision.contacts)
                {
                    Rigidbody otherRB = contact.otherCollider.GetComponent<Rigidbody>();
                    if (otherRB != null)
                    {
                        Vector3 reducedForce = rb.velocity * hardCollisionForceReduction;
                        otherRB.AddForceAtPosition(reducedForce, contact.point, ForceMode.Impulse);
                    }
                }
                rb.velocity *= hardCollisionForceReduction;
            }
            Debug.Log("Hard Mode: Hit landed with reduced impact");
        }
        
        // Medium mode: split on first impact (if not already split)
        if (DifficultyManager.currentDifficulty == DifficultyManager.Difficulty.Medium && !hasSplit)
        {
            hasSplit = true;
            SplitProjectile(collision);
        }
    }
    
    void SplitProjectile(Collision collision)
    {
        Debug.Log("Medium Mode: Splitting projectile!");
        
        GameObject originalPrefab = Resources.Load<GameObject>("Projectile");
        if (originalPrefab == null)
        {
            Slingshot slingshot = FindObjectOfType<Slingshot>();
            if (slingshot != null)
                originalPrefab = slingshot.projectilePrefab;
        }
        
        if (originalPrefab != null)
        {
            for (int i = 0; i < 2; i++)
            {
                GameObject splitBall = Instantiate(originalPrefab, transform.position, Quaternion.identity);
                splitBall.transform.localScale = Vector3.one * 0.6f;
                
                Rigidbody splitRB = splitBall.GetComponent<Rigidbody>();
                if (splitRB != null)
                {
                    Vector3 randomDir = Random.insideUnitSphere.normalized;
                    splitRB.velocity = randomDir * rb.velocity.magnitude * 0.8f;
                    splitRB.isKinematic = false;
                }
                
                ProjectileModifier modifier = splitBall.GetComponent<ProjectileModifier>();
                if (modifier == null)
                    modifier = splitBall.AddComponent<ProjectileModifier>();
                
                modifier.hasSplit = true;
            }
        }
        
        Destroy(gameObject);
    }
}