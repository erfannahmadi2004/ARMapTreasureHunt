using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

namespace ARMapHunt.Scenario1
{
    public class FirstScenarioQuestionDisplay : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField]
        private UIDocument questionDocument;

        [SerializeField]
        private UIDocument optionsDocument;

        [Header("Scenario")]
        [SerializeField]
        private UnityEvent closeScenario = new();

        [SerializeField]
        private float closeTime = 4f;

        [Header("Entrance Animation")]
        [SerializeField]
        private float entranceDuration = 0.6f;

        [SerializeField]
        private float entranceDelay = 0.15f;

        [SerializeField]
        private float entranceExtraDistance = 300f;

        [SerializeField]
        private float entranceStartScale = 0.7f;

        [Header("Wrong Answer Animation")]
        [SerializeField]
        private float wrongShakeAmount = 18f;

        [SerializeField]
        private float wrongShakeSpeed = 35f;

        [SerializeField]
        private float wrongDuration = 0.45f;

        [SerializeField]
        private Color wrongColor =
            new Color(0.9f, 0.12f, 0.12f, 1f);

        [Header("Correct Answer Animation")]
        [SerializeField]
        private float correctScale = 1.35f;

        [SerializeField]
        private float correctDuration = 0.6f;

        [SerializeField]
        private float correctColorDelay = 0.25f;

        [SerializeField]
        private Color correctColor =
            new Color(0.2f, 0.85f, 0.3f, 1f);

        [Header("Exit Animation")]
        [SerializeField]
        private float exitDuration = 0.5f;

        [SerializeField]
        private float exitExtraDistance = 300f;


        // =========================================================
        // QUESTION UI
        // =========================================================

        private Button seeOptionsButton;


        // =========================================================
        // OPTIONS UI
        // =========================================================

        private Button option1Button;
        private Button option2Button;
        private Button option3Button;

        private Label optionsText;

        private VisualElement optionsRoot;
        private VisualElement cardsContainer;


        // =========================================================
        // STATE
        // =========================================================

        private bool optionsShown;
        private bool answerLocked;

        private Coroutine wrongCoroutine;


        // =========================================================
        // UNITY
        // =========================================================

        private void Awake()
        {
            if (questionDocument == null)
            {
                Debug.LogError(
                    "Question UIDocument is not assigned.",
                    this
                );
            }

            if (optionsDocument == null)
            {
                Debug.LogError(
                    "Options UIDocument is not assigned.",
                    this
                );
            }
        }


        private void OnEnable()
        {
            InitializeQuestion();
            InitializeOptions();
        }


        private void OnDisable()
        {
            RemoveListeners();

            if (wrongCoroutine != null)
            {
                StopCoroutine(wrongCoroutine);
                wrongCoroutine = null;
            }

            CancelInvoke(nameof(CloseScenario));
        }


        // =========================================================
        // QUESTION
        // =========================================================

        private void InitializeQuestion()
        {
            if (questionDocument == null)
                return;

            VisualElement root =
                questionDocument.rootVisualElement;

            if (root == null)
                return;

            seeOptionsButton =
                root.Q<Button>("SeeQuestion1");

            if (seeOptionsButton == null)
            {
                Debug.LogError(
                    "Could not find 'SeeQuestion1' button.",
                    this
                );

                return;
            }

            seeOptionsButton.clicked -=
                OnSeeOptionsClicked;

            seeOptionsButton.clicked +=
                OnSeeOptionsClicked;
        }


        // =========================================================
        // OPTIONS
        // =========================================================

        private void InitializeOptions()
        {
            if (optionsDocument == null)
                return;

            optionsRoot =
                optionsDocument.rootVisualElement;

            if (optionsRoot == null)
            {
                Debug.LogError(
                    "Options UIDocument root is null.",
                    this
                );

                return;
            }


            // -----------------------------------------------------
            // Find elements
            // -----------------------------------------------------

            option1Button =
                optionsRoot.Q<Button>("Choice1");

            option2Button =
                optionsRoot.Q<Button>("Choice2");

            option3Button =
                optionsRoot.Q<Button>("Choice3");

            optionsText =
                optionsRoot.Q<Label>("OptionsLabel");

            cardsContainer =
                optionsRoot.Q<VisualElement>(
                    "CardsContainer"
                );


            // -----------------------------------------------------
            // Validation
            // -----------------------------------------------------

            if (option1Button == null)
            {
                Debug.LogError(
                    "Choice1 not found.",
                    this
                );
            }

            if (option2Button == null)
            {
                Debug.LogError(
                    "Choice2 not found.",
                    this
                );
            }

            if (option3Button == null)
            {
                Debug.LogError(
                    "Choice3 not found.",
                    this
                );
            }

            if (optionsText == null)
            {
                Debug.LogWarning(
                    "OptionsLabel not found.",
                    this
                );
            }

            if (cardsContainer == null)
            {
                Debug.LogError(
                    "CardsContainer not found.",
                    this
                );
            }


            // -----------------------------------------------------
            // Listeners
            // -----------------------------------------------------

            RemoveOptionListeners();

            if (option1Button != null)
            {
                option1Button.clicked +=
                    Wrong1Clicked;
            }

            if (option2Button != null)
            {
                option2Button.clicked +=
                    Wrong2Clicked;
            }

            if (option3Button != null)
            {
                option3Button.clicked +=
                    CorrectClicked;
            }


            // -----------------------------------------------------
            // Hide Options
            // -----------------------------------------------------

            optionsRoot.style.display =
                DisplayStyle.None;


            Debug.Log(
                "Options UI initialized.",
                this
            );
        }


        // =========================================================
        // SHOW OPTIONS
        // =========================================================

        private void OnSeeOptionsClicked()
        {
            if (optionsShown)
                return;

            if (optionsRoot == null)
                return;

            optionsShown = true;
            answerLocked = false;


            // Show root

            optionsRoot.style.display =
                DisplayStyle.Flex;


            // Wait for layout calculation

            optionsRoot.schedule.Execute(
                () =>
                {
                    PrepareButtonsForEntrance();

                    StartCoroutine(
                        ShowOptions()
                    );
                }
            );
        }


        // =========================================================
        // PREPARE BUTTONS
        // =========================================================

        private void PrepareButtonsForEntrance()
        {
            if (optionsRoot == null)
                return;


            float width =
                optionsRoot.resolvedStyle.width;

            float height =
                optionsRoot.resolvedStyle.height;


            if (width <= 0f)
                width = Screen.width;

            if (height <= 0f)
                height = Screen.height;


            float horizontalDistance =
                width +
                entranceExtraDistance;

            float verticalDistance =
                height +
                entranceExtraDistance;


            // LEFT

            PrepareButton(
                option1Button,
                -horizontalDistance,
                0f,
                -25f
            );


            // TOP

            PrepareButton(
                option2Button,
                0f,
                -verticalDistance,
                20f
            );


            // RIGHT

            PrepareButton(
                option3Button,
                horizontalDistance,
                0f,
                25f
            );
        }


        private void PrepareButton(
            VisualElement button,
            float x,
            float y,
            float rotation)
        {
            if (button == null)
                return;


            button.style.translate =
                new Translate(
                    x,
                    y
                );


            button.style.rotate =
                new Rotate(
                    Angle.Degrees(
                        rotation
                    )
                );


            button.style.scale =
                new Scale(
                    new Vector2(
                        entranceStartScale,
                        entranceStartScale
                    )
                );


            button.style.opacity =
                0f;


            button.style.display =
                DisplayStyle.Flex;
        }


        // =========================================================
        // ENTRANCE
        // =========================================================

        private IEnumerator ShowOptions()
        {
            float width =
                optionsRoot.resolvedStyle.width;

            float height =
                optionsRoot.resolvedStyle.height;


            if (width <= 0f)
                width = Screen.width;

            if (height <= 0f)
                height = Screen.height;


            float horizontalDistance =
                width +
                entranceExtraDistance;

            float verticalDistance =
                height +
                entranceExtraDistance;


            // -----------------------------------------------------
            // LEFT
            // -----------------------------------------------------

            yield return StartCoroutine(
                AnimateEntrance(
                    option1Button,
                    -horizontalDistance,
                    0f,
                    -25f
                )
            );


            yield return new WaitForSeconds(
                entranceDelay
            );


            // -----------------------------------------------------
            // TOP
            // -----------------------------------------------------

            yield return StartCoroutine(
                AnimateEntrance(
                    option2Button,
                    0f,
                    -verticalDistance,
                    20f
                )
            );


            yield return new WaitForSeconds(
                entranceDelay
            );


            // -----------------------------------------------------
            // RIGHT
            // -----------------------------------------------------

            yield return StartCoroutine(
                AnimateEntrance(
                    option3Button,
                    horizontalDistance,
                    0f,
                    25f
                )
            );
        }


        private IEnumerator AnimateEntrance(
            VisualElement element,
            float startX,
            float startY,
            float startRotation)
        {
            if (element == null)
                yield break;


            float time = 0f;


            while (time < entranceDuration)
            {
                time += Time.deltaTime;


                float t =
                    Mathf.Clamp01(
                        time /
                        entranceDuration
                    );


                // Ease out

                float eased =
                    1f -
                    Mathf.Pow(
                        1f - t,
                        3f
                    );


                // Position

                float x =
                    Mathf.Lerp(
                        startX,
                        0f,
                        eased
                    );

                float y =
                    Mathf.Lerp(
                        startY,
                        0f,
                        eased
                    );


                element.style.translate =
                    new Translate(
                        x,
                        y
                    );


                // Rotation

                float rotation =
                    Mathf.Lerp(
                        startRotation,
                        0f,
                        eased
                    );


                element.style.rotate =
                    new Rotate(
                        Angle.Degrees(
                            rotation
                        )
                    );


                // Scale

                float scale =
                    Mathf.Lerp(
                        entranceStartScale,
                        1f,
                        eased
                    );


                element.style.scale =
                    new Scale(
                        new Vector2(
                            scale,
                            scale
                        )
                    );


                // Fade

                element.style.opacity =
                    eased;


                yield return null;
            }


            // Final state

            element.style.translate =
                new Translate(
                    0f,
                    0f
                );


            element.style.rotate =
                new Rotate(
                    Angle.Degrees(
                        0f
                    )
                );


            element.style.scale =
                new Scale(
                    Vector2.one
                );


            element.style.opacity =
                1f;
        }


        // =========================================================
        // WRONG ANSWER
        // =========================================================

        private void Wrong1Clicked()
        {
            WrongClicked(
                option1Button
            );
        }


        private void Wrong2Clicked()
        {
            WrongClicked(
                option2Button
            );
        }


        private void WrongClicked(
            VisualElement button)
        {
            if (answerLocked)
                return;

            if (button == null)
                return;


            if (optionsText != null)
            {
                optionsText.text =
                    "دوباره تلاش کن";
            }


            if (wrongCoroutine != null)
            {
                StopCoroutine(
                    wrongCoroutine
                );
            }


            wrongCoroutine =
                StartCoroutine(
                    WrongAnimation(
                        button
                    )
                );
        }


        private IEnumerator WrongAnimation(
            VisualElement button)
        {
            if (button == null)
                yield break;


            // Save current color

            Color originalColor =
                button.resolvedStyle.backgroundColor;


            // RED

            button.style.backgroundColor =
                wrongColor;


            float time = 0f;


            while (time < wrongDuration)
            {
                time += Time.deltaTime;


                float t =
                    Mathf.Clamp01(
                        time /
                        wrongDuration
                    );


                float strength =
                    Mathf.Lerp(
                        wrongShakeAmount,
                        0f,
                        t
                    );


                float shake =
                    Mathf.Sin(
                        time *
                        wrongShakeSpeed
                    ) *
                    strength;


                button.style.translate =
                    new Translate(
                        shake,
                        0f
                    );


                yield return null;
            }


            // Reset position

            button.style.translate =
                new Translate(
                    0f,
                    0f
                );


            // Restore color

            button.style.backgroundColor =
                originalColor;


            wrongCoroutine = null;
        }


        // =========================================================
        // CORRECT ANSWER
        // =========================================================

        private void CorrectClicked()
        {
            if (answerLocked)
                return;

            answerLocked = true;


            if (optionsText != null)
            {
                optionsText.text =
                    "کاملاً درسته!";
            }


            StartCoroutine(
                CorrectAnimation()
            );
        }


        private IEnumerator CorrectAnimation()
        {
            if (option3Button == null)
                yield break;


            // -----------------------------------------------------
            // GREEN
            // -----------------------------------------------------

            option3Button.style.backgroundColor =
                correctColor;


            yield return new WaitForSeconds(
                correctColorDelay
            );


            // -----------------------------------------------------
            // EXIT WRONG 1
            // -----------------------------------------------------

            StartCoroutine(
                ExitButton(
                    option1Button,
                    -1f,
                    0f
                )
            );


            // -----------------------------------------------------
            // EXIT WRONG 2
            // -----------------------------------------------------

            StartCoroutine(
                ExitButton(
                    option2Button,
                    1f,
                    0f
                )
            );


            // -----------------------------------------------------
            // MOVE CORRECT TO SCREEN CENTER
            // -----------------------------------------------------

            yield return StartCoroutine(
                MoveCorrectToScreenCenter()
            );


            // -----------------------------------------------------
            // CLOSE
            // -----------------------------------------------------

            CancelInvoke(
                nameof(CloseScenario)
            );


            Invoke(
                nameof(CloseScenario),
                closeTime
            );
        }


        // =========================================================
        // EXIT WRONG BUTTON
        // =========================================================

        private IEnumerator ExitButton(
            VisualElement button,
            float direction,
            float unusedRotation)
        {
            if (button == null)
                yield break;


            float width =
                optionsRoot.resolvedStyle.width;


            if (width <= 0f)
                width = Screen.width;


            float distance =
                width +
                exitExtraDistance;


            float targetX =
                direction *
                distance;


            Vector3 currentTranslate =
    button.resolvedStyle.translate;

            float startX = currentTranslate.x;
            float startY = currentTranslate.y;


            float time = 0f;


            while (time < exitDuration)
            {
                time += Time.deltaTime;


                float t =
                    Mathf.Clamp01(
                        time /
                        exitDuration
                    );


                // Smooth acceleration

                float eased =
                    t * t * t;


                float x =
                    Mathf.Lerp(
                        startX,
                        targetX,
                        eased
                    );


                float y =
                    Mathf.Lerp(
                        startY,
                        startY - 80f,
                        eased
                    );


                button.style.translate =
                    new Translate(
                        x,
                        y
                    );


                button.style.rotate =
                    new Rotate(
                        Angle.Degrees(
                            Mathf.Lerp(
                                0f,
                                direction * 30f,
                                eased
                            )
                        )
                    );


                button.style.opacity =
                    1f - eased;


                yield return null;
            }


            button.style.display =
                DisplayStyle.None;
        }


        // =========================================================
        // MOVE CORRECT TO SCREEN CENTER
        // =========================================================

        private IEnumerator MoveCorrectToScreenCenter()
        {
            if (optionsRoot == null || option3Button == null)
                yield break;

            // اجازه بده UI Toolkit layout را کامل کند
            yield return null;

            // ---------------------------------------------------------
            // Current card world position
            // ---------------------------------------------------------

            Rect cardWorldRect =
                option3Button.worldBound;

            Vector2 currentCenter =
                cardWorldRect.center;


            // ---------------------------------------------------------
            // Screen / Root center
            // ---------------------------------------------------------

            Rect rootWorldRect =
                optionsRoot.worldBound;

            Vector2 targetCenter =
                rootWorldRect.center;


            // ---------------------------------------------------------
            // Difference
            // ---------------------------------------------------------

            Vector2 movement =
                targetCenter -
                currentCenter;


            Debug.Log(
                $"Correct Card Current Center: {currentCenter}"
            );

            Debug.Log(
                $"Correct Card Target Center: {targetCenter}"
            );

            Debug.Log(
                $"Correct Card Movement: {movement}"
            );


            // ---------------------------------------------------------
            // Current translate
            // ---------------------------------------------------------

            Vector3 translate =
                option3Button.resolvedStyle.translate;

            Vector2 startTranslate =
                new Vector2(
                    translate.x,
                    translate.y
                );


            // ---------------------------------------------------------
            // Animation
            // ---------------------------------------------------------

            float time = 0f;

            while (time < correctDuration)
            {
                time += Time.deltaTime;

                float t =
                    Mathf.Clamp01(
                        time /
                        correctDuration
                    );


                // Smooth ease-out

                float eased =
                    1f -
                    Mathf.Pow(
                        1f - t,
                        3f
                    );


                // -----------------------------------------------------
                // Move
                // -----------------------------------------------------

                Vector2 currentTranslate =
                    startTranslate +
                    movement * eased;


                option3Button.style.translate =
                    new Translate(
                        currentTranslate.x,
                        currentTranslate.y
                    );


                // -----------------------------------------------------
                // Scale
                // -----------------------------------------------------

                float scale =
                    Mathf.Lerp(
                        1f,
                        correctScale,
                        eased
                    );


                option3Button.style.scale =
                    new Scale(
                        new Vector2(
                            scale,
                            scale
                        )
                    );


                yield return null;
            }


            // ---------------------------------------------------------
            // IMPORTANT:
            // Do NOT recalculate position here.
            // Keep exactly the last calculated position.
            // ---------------------------------------------------------

            Vector2 finalTranslate =
                startTranslate +
                movement;


            option3Button.style.translate =
                new Translate(
                    finalTranslate.x,
                    finalTranslate.y
                );


            option3Button.style.scale =
                new Scale(
                    new Vector2(
                        correctScale,
                        correctScale
                    )
                );
        }


        // =========================================================
        // CLOSE SCENARIO
        // =========================================================

        private void CloseScenario()
        {
            closeScenario?.Invoke();
        }


        // =========================================================
        // CLEANUP
        // =========================================================

        private void RemoveListeners()
        {
            if (seeOptionsButton != null)
            {
                seeOptionsButton.clicked -=
                    OnSeeOptionsClicked;
            }


            RemoveOptionListeners();
        }


        private void RemoveOptionListeners()
        {
            if (option1Button != null)
            {
                option1Button.clicked -=
                    Wrong1Clicked;
            }


            if (option2Button != null)
            {
                option2Button.clicked -=
                    Wrong2Clicked;
            }


            if (option3Button != null)
            {
                option3Button.clicked -=
                    CorrectClicked;
            }
        }
    }
}