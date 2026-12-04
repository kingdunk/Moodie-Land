using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MoodieLand
{
    /// <summary>
    /// Moodie Harbor — the central map. Unlocks areas in order and shows their
    /// badges. The ending unlocks once all three areas are complete.
    /// The introduction only plays the first time the player arrives.
    /// </summary>
    public class HarborController : SceneBase
    {
        [Header("Map")]
        public ClickableProp[] portals = new ClickableProp[3];
        public Image[] portalBadges = new Image[3];
        public Text[] portalStates = new Text[3];
        public Sprite[] badgeSprites = new Sprite[3];
        public Sprite lockedSprite;
        public Text progressText;
        public Button endingButton;
        public Text endingLabel;
        public Button[] lockedEndingGroup;
        public RectTransform moodTree;

        static readonly string[] names = { "Rainbow Forest", "Blocky Village", "Cloudy Cove" };
        static readonly string[] guidance =
        {
            "Start with Rainbow Forest.",
            "Blocky Village is unlocked. You can play it now!",
            "Cloudy Cove is unlocked. You can play it now!",
            "You earned all three badges. Visit the Mood Tree!"
        };

        ProgressManager progress;
        Material lockedPortalMaterial;
        Material[] portalMaterials;
        bool introFinished;
        bool showingLockedHint;
        int pendingLockedPortal = -1;

        int NextLevelIndex
        {
            get
            {
                int index = 0;
                while (index < names.Length && progress != null && progress.IsCompleted(index))
                    index++;
                return index;
            }
        }

        protected override IEnumerator Flow()
        {
            levelId = "Harbor";
            if (hud != null)
            {
                hud.SetTitle("Moodie Harbor");
                hud.SetBackAction(() => GameManager.I?.GoMainMenu());
            }
            progress = ProgressManager.I;
            if (progress != null) progress.Changed += RefreshMap;

            var lockedShader = Resources.Load<Shader>("HarborLockedPortal");
            if (lockedShader != null)
                lockedPortalMaterial = new Material(lockedShader);

            portalMaterials = new Material[portals.Length];
            for (int i = 0; i < portals.Length; i++)
            {
                var portalImage = portals[i]?.image;
                if (portalImage != null) portalMaterials[i] = portalImage.material;
            }

            RefreshMap();

            if (moodTree != null) StartCoroutine(UIFx.FloatLoop(moodTree, 5f, 1.1f));

            // wire the map first so nothing has to be clicked through before playing
            for (int i = 0; i < portals.Length; i++)
            {
                int index = i;
                var portal = portals[i];
                if (portal == null) continue;
                portal.Clicked += _ => Enter(index);
                if (portal.button != null)
                {
                    portal.button.interactable = true;
                    portal.button.onClick.AddListener(() => TryShowLockedHint(index));
                }
            }

            if (endingButton != null)
            {
                endingButton.onClick.AddListener(TryEnding);
                endingButton.gameObject.SetActive(false);
            }

            bool firstVisit = progress == null || !progress.harborIntroSeen;
            if (firstVisit)
            {
                if (progress != null)
                {
                    progress.harborIntroSeen = true;
                    progress.Save();
                }

                yield return Banner("Moodie Harbor", guidance[NextLevelIndex]);

                yield return Say(
                    DialogueLine.Narrator("The cloud boat drifts into Moodie Harbor. The great Mood Tree glows in the middle of the island."),
                    new DialogueLine("pip", "Pip", "Welcome! " + guidance[NextLevelIndex], "waving"));
            }

            // the button sits where the dialogue box lives, so it only appears once
            // the (optional) introduction is out of the way
            if (endingButton != null)
            {
                endingButton.gameObject.SetActive(true);
                RefreshMap();
            }

            var pip = Find("pip");
            if (pip != null)
                StartCoroutine(BlinkWhileWaiting(pip, firstVisit));

            introFinished = true;
            if (pendingLockedPortal >= 0) TryShowLockedHint(pendingLockedPortal);
        }

        void OnDestroy()
        {
            if (progress != null) progress.Changed -= RefreshMap;
            if (lockedPortalMaterial != null) Destroy(lockedPortalMaterial);
        }

        IEnumerator BlinkWhileWaiting(CharacterView pip, bool greet)
        {
            if (greet)
            {
                pip.SetExpression("inviting");
                yield return Hold(0.8f);
                if (pip == null) yield break;
            }
            pip.SetExpression("idle", false);
            while (pip != null)
            {
                yield return Hold(3.8f);
                if (pip == null) yield break;
                pip.SetExpression("blink", false);
                yield return Hold(0.14f);
                if (pip != null) pip.SetExpression("idle", false);
            }
        }

        void RefreshMap()
        {
            int nextLevel = NextLevelIndex;
            int done = progress != null ? progress.CompletedCount : 0;
            SetTaskIndex(nextLevel, names.Length, guidance[nextLevel]);

            for (int i = 0; i < portals.Length; i++)
            {
                bool complete = progress != null && progress.IsCompleted(i);
                bool unlocked = i <= nextLevel;

                if (portalBadges != null && i < portalBadges.Length && portalBadges[i] != null)
                {
                    portalBadges[i].gameObject.SetActive(complete);
                    if (complete)
                    {
                        portalBadges[i].sprite = badgeSprites != null && i < badgeSprites.Length ? badgeSprites[i] : null;
                        portalBadges[i].color = Color.white;
                    }
                }

                if (portalStates != null && i < portalStates.Length && portalStates[i] != null)
                {
                    if (!unlocked) portalStates[i].text = "Locked";
                    else portalStates[i].text = complete ? "Completed" : "Ready to play";
                }

                var portal = portals[i];
                if (portal == null) continue;

                portal.SetCaption(names[i]);
                portal.SetInteractable(unlocked);
                if (portal.image != null)
                    portal.image.material = unlocked ? portalMaterials[i] : lockedPortalMaterial;
            }

            if (progressText != null)
                progressText.text = done + " of 3 places explored";

            bool all = progress != null && progress.AllCompleted;

            if (endingButton != null)
                endingButton.interactable = all;

            if (endingLabel != null)
                endingLabel.text = all ? "Visit the Mood Tree" : "Mood Tree (visit all 3 places)";

            if (lockedEndingGroup != null)
                foreach (var b in lockedEndingGroup)
                    if (b != null) b.gameObject.SetActive(!all);
        }

        void Enter(int index)
        {
            if (index > NextLevelIndex) return;
            AudioManager.I?.PlayWhoosh();
            GameManager.I?.GoLevel(index);
        }

        void TryShowLockedHint(int index)
        {
            int nextLevel = NextLevelIndex;
            if (index <= nextLevel || showingLockedHint || dialogue == null || GameManager.I?.IsLoading == true)
                return;

            if (!introFinished)
            {
                pendingLockedPortal = index;
                return;
            }

            string area = nextLevel == 0 ? "This area" : names[index];
            string text = $"{area} is still locked. Play {names[nextLevel]} and earn its badge first.";

            showingLockedHint = true;
            if (endingButton != null) endingButton.gameObject.SetActive(false);
            dialogue.PlayOne(DialogueLine.Narrator(text), () =>
            {
                showingLockedHint = false;
                if (endingButton != null) endingButton.gameObject.SetActive(true);
            });
        }

        void TryEnding()
        {
            if (ProgressManager.I != null && ProgressManager.I.AllCompleted)
            {
                AudioManager.I?.PlaySuccess();
                GameManager.I?.GoEnding();
            }
            else
            {
                AudioManager.I?.PlaySoftError();
                Info("Visit all three places first.");
                Gentle("The Mood Tree is still sleeping. Explore the three areas.");
            }
        }
    }
}
