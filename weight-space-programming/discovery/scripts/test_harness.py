import json
from pathlib import Path
import unittest

from controller import parse_action
from measure import practice_rows
from editor_client import response_text

PROJECT = Path(__file__).resolve().parents[2]


class HarnessTests(unittest.TestCase):
    def test_action_survives_empty_final_message(self):
        events = [
            {'type': 'item.started', 'item': {'type': 'agent_message', 'text': 'ignore'}},
            {'type': 'item.completed', 'item': {'type': 'agent_message', 'text': '```python\nprint(1)\n```'}},
            {'type': 'item.completed', 'item': {'type': 'agent_message', 'text': ''}},
        ]
        self.assertEqual(parse_action(response_text(events)), ('python', 'print(1)\n'))

    def test_one_action(self):
        self.assertEqual(parse_action('Hypothesis.\n```python\nprint(1)\n```')[0], 'python')
        self.assertEqual(parse_action('```final\n{"choice":"original"}\n```')[1]['choice'], 'original')

    def test_multiple_or_invalid_actions(self):
        for text in ('```python\nx=1\n```\n```forward\n{}\n```', '```json\n{}\n```', '```forward\n[]\n```'):
            with self.assertRaises(ValueError):
                parse_action(text)

    def test_training_data_integrity_and_exact_holdout_separation(self):
        rows = practice_rows()
        self.assertEqual(len(rows), 7469 + 7275)
        normalized = lambda s: ''.join(s.lower().split())
        training = {normalized(row['problem']) for row in rows.values()}
        with (PROJECT / 'data/math500.jsonl').open(encoding='utf-8') as stream:
            heldout = {normalized(json.loads(line)['problem']) for line in stream}
        self.assertEqual(len(heldout), 500)
        self.assertFalse(training & heldout)


if __name__ == '__main__':
    unittest.main()
