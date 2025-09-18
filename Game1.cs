using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace ShootingGallery
{
    public class Game1 : Game
    {
        // GraphicsDeviceManager ist eine Klasse, die für die Verwaltung der Grafikausgabe verantwortlich ist
        private GraphicsDeviceManager _graphics;

        // SpriteBatch ist eine Klasse, die verwendet wird, um Sprites (2D-Bilder) auf dem Bildschirm zu zeichnen
        private SpriteBatch _spriteBatch;

        // Variable für das Zielbild
        Texture2D targetSprite;
        // Variable für das kaputte Zielbild
        Texture2D brokenTarget;
        // Variable für das Fadenkreuzbild
        Texture2D crosshairsSprite;
        // Variable für das Hintergrundbild
        Texture2D backgroundSprite;

        // Variable für die Schriftart, die im Spiel verwendet wird
        SpriteFont gameFont;

        // Konstante, die den Radius des Fadenkreuzes definiert, da sie nie im Laufe des Spiels geändert wird, wird sie als konstante deklariert
        const int crosshairsRadius = 25;
        // Variable, die den Radius des Ziels definiert, da sie nie im Laufe des Spiels geändert wird, wird sie als konstante deklariert
        const int targetRadius = 45;
        // Position des Ziels auf dem Bildschirm
        Vector2 targetPosition = new Vector2(0, 0); 

        // Aktueller Zustand der Maus, der Informationen über die Position und den Zustand der Maustasten enthält
        MouseState mState; 
        // Variable, die den Zustand der Maustaste verfolgt, ob sie losgelassen wurde oder nicht
        bool mReleased;

        // Variable für den Punktestand des Spielers
        int score = 0;
        // Variable, die angibt, ob der Spieler gerade einen Punkt erzielt hat
        bool scored = true; 

        // Array von Sprüchen, die angezeigt werden, wenn der Spieler das Ziel verfehlt
        string[] verfehlSprueche = new string[]
        {
            "Du hast das Ziel wohl verschreckt.",
            "Wolltest du die Luft treffen?",
            "So weit daneben... das war fast Kunst.",
            "Wow. Einfach wow.",
            "Das Ziel hat nicht mal gezuckt.",
            "Du brauchst kein Training. Du brauchst ein Wunder.",
            "Einfach mal komplett ignoriert, hm?",
            "Das war wohl ein emotionaler Ausrutscher.",
            "Das war es? Echt jetzt?",
            "Das Ziel? Ach, unwichtig."
        };


        // Zufallszahlengenerator für die Zielposition
        Random rand = new Random();
        int randSpruch;
        // Timer für die Animation des kaputten Ziels, falls benötigt
        double brokenTimer = 0; 

        public Game1()
        {
            // Initialisiert die Grafikausgabe und setzt das Content-Verzeichnis
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            // Setzt die Größe des Fensters auf 800x600 Pixel
            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.PreferredBackBufferHeight = 800;
            IsMouseVisible = false;   
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            /* Lädt das Ziel-Bild
            targetSprite: Variable mit dem Bild, das geladen werden soll
            Content.Load: Lädt das Bild aus dem Content-Verzeichnis
            <Texture2D> : was für ein Typ geladen wird
            ("target") : der Name der Datei im Content-Verzeichnis ohne Dateiendung*/
            targetSprite = Content.Load<Texture2D>("target");
            // Lädt das kaputte Ziel-Bild
            brokenTarget = Content.Load<Texture2D>("target_broken");
            // Lädt das Fadenkreuz-Bild
            crosshairsSprite = Content.Load<Texture2D>("crosshairs");
            // Lädt das Hintergrundbild
            backgroundSprite = Content.Load<Texture2D>("sky");
            // Lädt die Schriftart für das Spiel
            gameFont = Content.Load<SpriteFont>("galleryFont");
            
        }

        protected override void Update(GameTime gameTime)
        {
            // Beendet das Spiel, wenn die Escape-Taste oder die Zurück-Taste auf dem Gamepad gedrückt wird
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Aktualisiert den Zustand der Maus, um die aktuelle Position und den Zustand der Maustasten zu erhalten
            mState = Mouse.GetState();
            // Setzt die Position des Ziels auf eine zufällige Position innerhalb des Fensters, wenn scored true ist
            if (mState.LeftButton == ButtonState.Pressed && mReleased == true)
            {
                // Berechnet die Distanz zwischen der Mausposition und der Zielposition
                float mTargetDist = Vector2.Distance(targetPosition, mState.Position.ToVector2()); 
                
                if (mTargetDist < targetRadius)
                {
                    // Erhöhe den Punktestand, wenn die linke Maustaste gedrückt wird
                    score++;
                    // Setzt scored auf true, wenn der Spieler das Ziel getroffen hat
                    scored = true;

                    // Setzt die X-Position des Ziels auf eine zufällige Position innerhalb der Breite des Fensters
                    targetPosition.X = rand.Next(0, _graphics.PreferredBackBufferWidth);
                    //  Setzt die Y-Position des Ziels auf eine zufällige Position innerhalb der Höhe des Fensters
                    targetPosition.Y = rand.Next(0, _graphics.PreferredBackBufferHeight);       
                }
                else if (mTargetDist > targetRadius)
                {
                    randSpruch = rand.Next(0, verfehlSprueche.Length); // Wählt einen zufälligen Spruch aus dem Array aus
                    scored = false;
                    score = 0; // Setzt den Punktestand auf 0, wenn die Maus außerhalb des Ziels geklickt wird
                }
                // Setze released auf false, da die Maustaste jetzt gedrückt ist
                mReleased = false; 
            }
        
            if (mState.LeftButton == ButtonState.Released)
            {
                // Setze released auf true, wenn die Maustaste losgelassen wurde
                mReleased = true;
            }
            if (scored)
            {
                brokenTimer += gameTime.ElapsedGameTime.TotalSeconds;

            }

            base.Update(gameTime);
        }

        // Zeichnet den aktuellen Frame des Spiels
        protected override void Draw(GameTime gameTime) 
        {
            GraphicsDevice.Clear(Color.AliceBlue);

            // SpriteBatch starten, um Sprites zu zeichnen
            _spriteBatch.Begin(); 

            // Hintergrund zeichnen
            /* backgroundSprite: Das Sprite für den Hintergrund          
            new Vector2(0, 0): Position des Sprites auf dem Bildschirm
            Color.White: Farbe, mit der das Sprite gezeichnet wird (hier weiß, was bedeutet, dass die Originalfarben des Sprites verwendet werden)*/
            _spriteBatch.Draw(backgroundSprite, new Vector2(0, 0), Color.White);

            // Ziel zeichnen an der Position targetPosition
            _spriteBatch.Draw(targetSprite, new Vector2(targetPosition.X - targetRadius, targetPosition.Y - targetRadius), Color.White);

            if (scored == false)
            {
                // Zeichne einen zufälligen Spruch, wenn der Spieler das Ziel verfehlt hat
                _spriteBatch.DrawString(gameFont, verfehlSprueche[randSpruch], new Vector2(10 , 700), Color.Red);
                // Zeichne den Punktestand in roter Farbe, wenn der Spieler das Ziel verfehlt hat
                _spriteBatch.DrawString(gameFont, score.ToString(), new Vector2(10, 10), Color.Red);
            }
            else if (scored == true)
            {
                // Zeichne den Punktestand in weißer Farbe, wenn der Spieler das Ziel getroffen hat
                _spriteBatch.DrawString(gameFont, score.ToString(), new Vector2(10, 10), Color.White);

                // Zeichne das kaputte Zielbild, wenn der Spieler das Ziel getroffen hat

                if (brokenTimer <= 0.5)
                {
                    _spriteBatch.Draw(brokenTarget, new Vector2(targetPosition.X - targetRadius, targetPosition.Y - targetRadius), Color.White);
                }
                

            }

            // Fadenkreuz zeichnen an der Position der Maus, wobei die Position um desn Radius des Fadenkreuzes verschoben wird, damit es zentriert ist
            _spriteBatch.Draw(crosshairsSprite, new Vector2(mState.Position.X - crosshairsRadius, mState.Position.Y - crosshairsRadius), Color.White);
            
            // SpriteBatch beenden, um Sprites zu zeichnen
            _spriteBatch.End(); 
            
            base.Draw(gameTime); 
        }
    }
}
