using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePairPrefab;

    public float spawnInterval = 2f;
    public float spawnX = 10f;

public float minPipeHeight = 1.5f;        // Chiều cao tối thiểu cho ống trên hoặc dưới
public float minGapSize = 4.5f;           // Khoảng trống nhỏ nhất
public float maxGapSize = 6.5f;           // Khoảng trống lớn nhất




    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnPipePair();
        }
    }

    void SpawnPipePair()
    {
        GameObject pair = Instantiate(pipePairPrefab);
        pair.transform.position = new Vector3(spawnX, 0, 0);

        Transform pipeTop = pair.transform.Find("PipeTop");
        Transform pipeBottom = pair.transform.Find("PipeBottom");

        if (pipeTop == null || pipeBottom == null)
        {
            Debug.LogError("Không tìm thấy PipeTop hoặc PipeBottom");
            return;
        }

        float screenTop = Camera.main.orthographicSize;
        float screenBottom = -Camera.main.orthographicSize;

        // Random gapSize trong khoảng cho phép
        float gapSize = Random.Range(minGapSize, maxGapSize);

        // Tính giới hạn random hợp lệ cho khe hở (gap)
        float minGapY = screenBottom + gapSize / 2f + minPipeHeight;
        float maxGapY = screenTop - gapSize / 2f - minPipeHeight;

        // Random vị trí khe giữa 2 ống
        float gapY = Random.Range(minGapY, maxGapY);

        // Tính chiều cao từng ống
        float bottomHeight = gapY - gapSize / 2f - screenBottom;
        float topHeight = screenTop - (gapY + gapSize / 2f);

        // Cập nhật scale (chiều cao)
        pipeBottom.localScale = new Vector3(1, bottomHeight, 1);
        pipeTop.localScale = new Vector3(1, -1*topHeight, 1);

        // Cập nhật vị trí (đặt đúng vào trần và sàn)
        float bottomY = screenBottom + bottomHeight / 2f;
        float topY = screenTop - topHeight / 2f;

        pipeBottom.localPosition = new Vector3(0, bottomY, 0);
        pipeTop.localPosition = new Vector3(0, topY, 0);
    }
}
