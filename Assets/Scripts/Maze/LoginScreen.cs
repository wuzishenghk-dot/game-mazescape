using UnityEngine;

namespace MazeGame
{
    // Presentation only. Provider authentication must be supplied by a real auth service.
    public partial class MazeGameManager
    {
        private string _loginMessage = "第三方登录即将开放，现在可以游客身份探索。";
        private GUIStyle _loginText;
        private static readonly Color LoginGold = new Color(.86f, .69f, .39f);

        public void ShowLogin()
        {
            CurrentState = GameState.Login;
            Time.timeScale = 0f;
            _loginMessage = "第三方登录即将开放，现在可以游客身份探索。";
        }

        public void ContinueAsGuest()
        {
            if (CurrentState != GameState.Login) return;
            ShowMainMenu();
        }

        public void RequestProviderLogin(string provider)
        {
            if (CurrentState != GameState.Login) return;
            _loginMessage = provider + " 登录尚未开放。请先选择游客探索。";
        }

        private static void LoginFill(Rect rect, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        private void LoginLabel(Rect rect, string text, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            if (_loginText == null) _loginText = new GUIStyle(GUI.skin.label) { wordWrap = true };
            _loginText.fontSize = size;
            _loginText.alignment = alignment;
            _loginText.normal.textColor = color;
            GUI.Label(rect, text, _loginText);
        }

        private bool LoginButton(Rect rect, string text, Color fill, Color ink)
        {
            bool hover = rect.Contains(Event.current.mousePosition);
            LoginFill(new Rect(rect.x - 1, rect.y - 1, rect.width + 2, rect.height + 2), hover ? LoginGold : new Color(.29f, .32f, .39f));
            LoginFill(rect, hover ? Color.Lerp(fill, Color.white, .08f) : fill);
            bool pressed = GUI.Button(rect, GUIContent.none, GUIStyle.none);
            LoginLabel(rect, text, 17, ink);
            return pressed;
        }

        private void DrawLogin(float width, float height)
        {
            LoginFill(new Rect(0, 0, width, height), new Color(.025f, .035f, .055f, .97f));
            // Deterministic masonry and glowing floor markings, without consuming gameplay RNG.
            for (int y = 0; y < height / 48 + 1; y++)
                for (int x = -1; x < width / 96 + 1; x++)
                {
                    float shade = .045f + ((x * x + y * 7) % 4) * .006f;
                    LoginFill(new Rect(x * 96 + (y % 2) * 48, y * 48, 94, 46), new Color(shade, shade * 1.2f, shade * 1.55f));
                }
            float left = (width - 880) / 2, top = (height - 540) / 2;
            LoginLabel(new Rect(left, top + 10, 430, 30), "M A Z E S C A P E", 18, LoginGold);
            LoginLabel(new Rect(left, top + 49, 430, 72), "迷宫探险", 48, new Color(.94f, .91f, .83f));
            LoginLabel(new Rect(left, top + 126, 430, 34), "迷雾之门 · Gates of Mist", 17, new Color(.59f, .66f, .73f));
            // Portal behind the existing four adventurers.
            for (int i = 0; i < 5; i++)
            {
                float inset = i * 12;
                LoginFill(new Rect(left + 105 + inset, top + 188 + inset, 220 - inset * 2, 228 - inset), new Color(.10f + i * .012f, .15f + i * .025f, .20f + i * .035f));
            }
            LoginFill(new Rect(left + 155, top + 238, 120, 178), new Color(.035f, .075f, .10f));
            for (int i = 0; i < 4; i++)
            {
                float x = left + 20 + i * 100;
                LoginFill(new Rect(x + 10, top + 418, 80, 4), LoginGold * .65f);
                var sprite = CharacterVisual.GetSprite(i, 0);
                if (sprite == null) continue;
                Rect uv = sprite.rect;
                uv.x /= sprite.texture.width; uv.width /= sprite.texture.width;
                uv.y /= sprite.texture.height; uv.height /= sprite.texture.height;
                float w = 130 * sprite.rect.width / sprite.rect.height;
                float bob = Mathf.Sin(Time.unscaledTime * 1.6f + i) * 3;
                GUI.DrawTextureWithTexCoords(new Rect(x + 50 - w / 2, top + 286 + bob, w, 130), sprite.texture, uv);
            }
            LoginLabel(new Rect(left, top + 451, 430, 30), "四位伙伴  /  随机关卡  /  地牢宝藏", 15, LoginGold);
            LoginLabel(new Rect(left, top + 484, 430, 25), "每一次出发，都是新的冒险", 14, new Color(.49f, .56f, .64f));

            float px = left + 470, py = top + 24;
            LoginFill(new Rect(px - 1, py - 1, 412, 492), new Color(.36f, .30f, .21f));
            LoginFill(new Rect(px, py, 410, 490), new Color(.065f, .082f, .115f));
            LoginFill(new Rect(px + 32, py, 70, 3), LoginGold);
            LoginLabel(new Rect(px + 32, py + 32, 346, 24), "冒 险 者 通 行 证", 13, LoginGold, TextAnchor.MiddleLeft);
            LoginLabel(new Rect(px + 32, py + 68, 346, 46), "欢迎来到迷宫", 30, Color.white, TextAnchor.MiddleLeft);
            LoginLabel(new Rect(px + 32, py + 118, 346, 28), "选择你的进入方式", 16, new Color(.6f, .66f, .74f), TextAnchor.MiddleLeft);
            if (LoginButton(new Rect(px + 32, py + 174, 346, 52), "Google 登录    ·    即将开放", new Color(.9f, .91f, .93f), new Color(.16f, .19f, .24f))) RequestProviderLogin("Google");
            if (LoginButton(new Rect(px + 32, py + 240, 346, 52), "X 登录    ·    即将开放", new Color(.035f, .043f, .06f), Color.white)) RequestProviderLogin("X");
            LoginLabel(new Rect(px + 32, py + 305, 346, 28), "────────   或   ────────", 13, new Color(.42f, .47f, .55f));
            if (LoginButton(new Rect(px + 32, py + 348, 346, 52), "以游客身份探索  →", LoginGold, new Color(.12f, .10f, .07f))) ContinueAsGuest();
            LoginLabel(new Rect(px + 32, py + 416, 346, 48), _loginMessage, 13, new Color(.64f, .69f, .76f));
            LoginLabel(new Rect(0, height - 32, width, 22), "游客模式 · 无需账号 · 暂不支持云端同步", 12, new Color(.43f, .49f, .57f));
        }
    }
}
