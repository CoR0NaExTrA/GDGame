using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DialogueSystems
{
    public class DialogueUI : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _typeSpeed = 10f;

        [Header("UI Elements")]
        [SerializeField] private GameObject _dialoguePanel;
        [SerializeField] private TextMeshProUGUI _textDisplayer;
        [SerializeField] private TextMeshProUGUI _nameDisplayer;
        [SerializeField] private Image _portraitDisplayer;
        [SerializeField] private Transform _choicesContainer;
        [SerializeField] private Button _choiceButtonTemplate;

        private DialogueManager _manager;

        private Coroutine _textCoroutine;

        private readonly List<Button> _choiceButtons = new();

        public event Action<int> ChoiceSelected;


        public void Show()
        {
            _dialoguePanel.SetActive(true);
        }

        public void Hide()
        {
            _dialoguePanel.SetActive(false);
        }

        public void DisplayLine(DialogueLine line)
        {
            var Speaker = line.Speaker;

            _nameDisplayer.text = Speaker.Name;

            var portrait = Speaker.GetPortrait(line.ExpressionId);

            _portraitDisplayer.sprite = portrait;
            DisplayText(line.Text);
        }

        public void DisplayChoices(IReadOnlyList<DialogueChoice> choices)
        {
            _choicesContainer.gameObject.SetActive(true);
            while (_choiceButtons.Count < choices.Count)
            {
                Button button = Instantiate(_choiceButtonTemplate, _choicesContainer);
                _choiceButtons.Add(button);
            }

            for (int i = 0; i < _choiceButtons.Count; i++)
            {
                Button button = _choiceButtons[i];

                if (i < choices.Count)
                {
                    button.gameObject.SetActive(true);
                }
                else
                {
                    button.gameObject.SetActive(false);
                }
                int index = i;
                button.GetComponentInChildren<TMP_Text>().text = choices[i].Text;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => ChoiceSelected?.Invoke(index));
                button.onClick.AddListener(() => _choicesContainer.gameObject.SetActive(false));
            }
        }

        public void Proceed()
        {
            if (_textCoroutine != null)
            {
                FinishTextTyping();
                return;
            }
            _manager.ProccessLine();
        }

        private void DisplayText(string text)
        {
            if (_textCoroutine != null)
            {
                StopCoroutine(_textCoroutine);
            }
            _textCoroutine = StartCoroutine(TypeText(text));
        }

        private IEnumerator TypeText(string text)
        {
            _textDisplayer.text = text;
            _textDisplayer.maxVisibleCharacters = 0;
            foreach (var ch in text)
            {
                _textDisplayer.maxVisibleCharacters++;
                yield return new WaitForSeconds(1f / _typeSpeed);
            }

            _textCoroutine = null;
        }

        private void FinishTextTyping()
        {
            StopCoroutine(_textCoroutine);
            _textCoroutine = null;

            _textDisplayer.maxVisibleCharacters = int.MaxValue;
        }

        private void Awake()
        {
            _choiceButtons.Add(_choiceButtonTemplate);

            _choicesContainer.gameObject.SetActive(false);
            _dialoguePanel.SetActive(false);
        }

        private void Start()
        {
            _manager = DialogueManager.Instance;
        }
    }
}

