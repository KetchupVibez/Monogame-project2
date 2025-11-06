using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Monogame_project2
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState, previousMouseState;

        Random generator;
        Texture2D spookyBackgroundTexture;
        Rectangle window;
        SoundEffect eatingSound;
        SpriteFont scoreFont;
        List<Texture2D> textures;
        List<Rectangle> lollipopRects;
        List<Texture2D> lollipopTextures;
        float seconds, respawnTime;
        Song spookyMusic;
        int score = 0;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            seconds = 0f;
            respawnTime = 0.7f;
            window = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
            generator = new Random();
            textures = new List<Texture2D>();
            lollipopRects = new List<Rectangle>();
            lollipopTextures = new List<Texture2D>();
            for (int i = 0; i < 10; i++)
            {
                lollipopRects.Add(new Rectangle(generator.Next(window.Width - 25), generator.Next(window.Height - 25), 35, 35));
            }   
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            spookyMusic = Content.Load<Song>("Sounds/spookyMusic");
            if (MediaPlayer.State != MediaState.Stopped)
            {
                MediaPlayer.Stop();
            }
            MediaPlayer.Play(spookyMusic);
            spookyBackgroundTexture = Content.Load<Texture2D>("Images/spookyBackground");
            eatingSound = Content.Load<SoundEffect>("Sounds/munch");
            scoreFont = Content.Load<SpriteFont>("Fonts/ScoreText");
            for (int i = 1; i <= 3; i++)
                textures.Add(Content.Load<Texture2D>("Images/candy" + i));
            for (int i = 0; i < lollipopRects.Count; i++)
                lollipopTextures.Add(textures[generator.Next(textures.Count)]);
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            mouseState = Mouse.GetState();
            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton != ButtonState.Pressed)
            {
                for (int i = 0; i < lollipopRects.Count; i++)
                {
                    if (lollipopRects[i].Contains(mouseState.Position))
                    {
                        lollipopRects.RemoveAt(i);
                        lollipopTextures.RemoveAt(i);
                        i--;
                        eatingSound.Play();
                        score += 1;
                    }
                }
            }
            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (seconds > respawnTime)
            {
                lollipopRects.Add(new Rectangle(generator.Next(window.Width - 25), generator.Next(window.Height - 25), 35, 35));
                lollipopTextures.Add(textures[generator.Next(textures.Count)]);
                seconds = 0f;
            }
            previousMouseState = mouseState;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(spookyBackgroundTexture, window, Color.White);
            _spriteBatch.DrawString(scoreFont, $"Score: {score}", new Vector2(10, 10), Color.White);
            for (int i = 0; i < lollipopRects.Count; i++)
                _spriteBatch.Draw(lollipopTextures[i], lollipopRects[i], Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
