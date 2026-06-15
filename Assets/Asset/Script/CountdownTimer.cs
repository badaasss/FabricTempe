using UnityEngine;

public class CountdownTimer : MonoBehaviour
{
public static CountdownTimer instance; // Singleton instance

    [Header("Timer")]
    public float durasiTimer;
    public float currentTime;

    public bool timerBerjalan;

    private BowlController currentBowl; // Referensi ke bowl yang sedang soaking

    private void Awake()
    {
        // Singleton pattern to ensure only one instance of CountdownTimer exists
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (timerBerjalan)
        {
            HitungTimer();
        }
    }

    public void HitungTimer()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;

            // Debug waktu
            Debug.Log("Sisa waktu: " + Mathf.Ceil(currentTime) + " detik");

            // Kalau selesai
            if (currentTime <= 0)
            {
                currentTime = 0;
                timerBerjalan = false;
                TimerSelesai();
            }
        }
    }

    public void SetTimer(float durasi, BowlController bowl = null)
    {
        durasiTimer = durasi;
        currentTime = durasi;
        timerBerjalan = true;
        currentBowl = bowl; // Simpan referensi ke bowl
    }

    public void TimerSelesai()
    {
        Debug.Log("Timer selesai!");

        // Update state bowl menjadi ReadyToCook
        if (currentBowl != null)
        {
            currentBowl.currentStateBowl = StateBowl.ReadyToCook;
            Debug.Log("Bowl state changed to ReadyToCook");
            currentBowl = null; // Reset referensi
        }
    }

    public void MulaiTimer()
    {
        
        timerBerjalan = true;
    }

    public void StopTimer()
    {
        timerBerjalan = false;
    }
}