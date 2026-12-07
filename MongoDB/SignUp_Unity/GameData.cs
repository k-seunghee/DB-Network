public class GameData 
{
    public int lives { get; set; }
    public float hp { get; set; }
    public int bullets { get; set; }
    public int bombs { get; set; }
    public int level { get; set; }

    // 로드 이전의 기본 생성자
    public GameData()
    {
        this.lives = 0;
        this.hp = 0;
        this.bullets = 0;
        this.bombs = 0;
        this.level = 0;
    }

    // 로드 이후의 생성자
    public GameData(int lives, float hp, int bullets, int bombs, int level)
    {
        this.lives = lives;
        this.hp = hp;
        this.bullets = bullets;
        this.bombs = bombs;
        this.level = level;
    }
}
