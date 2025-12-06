using UnityEngine;


public class Game : MonoBehaviour
{

    public GameObject Long;
    public GameObject Mid;
    public GameObject Short;
    public GameObject Pointer;
    public float baseSpeed = 1.0f; // 基础速度

    // 新增速度平滑参数
    public float acceleration = 2f; // 加速度系数
    public float minSpeed = 0.5f;   // 最小速度限制

    float MissTop;
    float MissBottom;
    float GoodTop;
    float GoodBottom;
    float PerfectTop;
    float PerfectBottom;

    // 新增运动控制变量
    float movementTime;            // 独立运动时间
    float currentSpeed;            // 实际当前速度
    float targetSpeed;             // 目标速度

    public static int score = 0;
    float timer = 0f;
    public static bool isGameOver = false;
    public static int stage = 1;
    public static bool restarting = false;

    public Animator sky;
    public Animator bg;

    public AudioSource Correct;
    public AudioSource Wrong;
    public AudioSource EndSound;

    public GameObject LoseText;
    public GameObject ResetText;
    public GameObject Cat;
    void Start()
    {
        // 初始化各区间坐标
        MissTop = Long.transform.Find("Top").position.y;
        MissBottom = Long.transform.Find("Bottom").position.y;
        GoodTop = Mid.transform.Find("Top").position.y;
        GoodBottom = Mid.transform.Find("Bottom").position.y;
        PerfectTop = Short.transform.Find("Top").position.y;
        PerfectBottom = Short.transform.Find("Bottom").position.y;

        movementTime = 0f;
        currentSpeed = baseSpeed;
        targetSpeed = baseSpeed;
        isGameOver = false;



    }

    void Update()
    {
            if (!isGameOver)
            {
                // 游戏进行逻辑
                HandleTimer();
                HandlePointerMovement();
                HandleInput();
                BlackScrean();
            }
            else
                Restart();
    }

    void HandleTimer()
    {
        timer += Time.deltaTime;
        if (timer >= 30f || score == 20)
        {
            isGameOver = true;
            Debug.Log("最终得分：" + score);
            Debug.Log(score >= 20 ? "成功" : "失败");
            if(score <20) 
            {
                LoseText.SetActive(true);
                Cat.SetActive(false);
            }
            EndSound.Play();
            ResetText.SetActive(true);

        }
    }

    void HandlePointerMovement()
    {
        // 速度平滑过渡
        targetSpeed = Mathf.Max(minSpeed, baseSpeed + score * 0.1f);
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        // 累积独立运动时间（核心修改）
        movementTime += Time.deltaTime * currentSpeed;

        // 使用独立时间计算位置
        float pingPongValue = Mathf.PingPong(movementTime, 1f);
        float newY = Mathf.Lerp(MissBottom, MissTop, pingPongValue);
        Pointer.transform.position = new Vector3(Pointer.transform.position.x, newY, Pointer.transform.position.z);
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGameOver == false)
        {
            float pointerY = Pointer.transform.position.y;

            if (pointerY >= PerfectBottom && pointerY <= PerfectTop)
            {
                Correct.Play();
                score += 1;
                Debug.Log("perfect | 得分：" + score);
            }
            else if (pointerY >= GoodBottom && pointerY <= GoodTop)
            {
                Debug.Log("good | 得分：" + score);
            }
            else if (pointerY >= MissBottom && pointerY <= MissTop)
            {
                Wrong.Play();
                score -= 1;
                Debug.Log("miss | 得分：" + score);
            }
        }
    }

    void BlackScrean()
    {
        if(!isGameOver)
        {
            sky.SetBool("Start", true);
            bg.SetBool("Start", true);
        }
        else
        {
            sky.SetBool("Start", false);
            bg.SetBool("Start", false);
        }
    }

    void Restart()
    {
        // 优化重启逻辑
        if (Input.GetKeyDown(KeyCode.Space))
        {
            timer = 0;
            score = 0;
            movementTime = 0;
            currentSpeed = baseSpeed;
            targetSpeed = baseSpeed;
            isGameOver = false;
            stage = 1;
            restarting = true;
            ResetText.SetActive(false);
            LoseText.SetActive(false);
            Cat.SetActive(true);


            // 重置动画状态
        }
    }
}