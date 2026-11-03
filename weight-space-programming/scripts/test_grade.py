import ast
import unittest
from pathlib import Path
from grade import extract, correct


class GradeTests(unittest.TestCase):
    def test_final_answer_after_thinking(self):
        self.assertEqual(extract(r"\boxed{1}</think>Thus \boxed{\frac{1}{2}}"), r"\frac{1}{2}")

    def test_unclosed_last_box_is_failure(self):
        self.assertIsNone(extract(r"\boxed{1} then \boxed{2"))

    def test_fbox_and_unbraced(self):
        self.assertEqual(extract(r"\fbox{7}"), "7")
        self.assertEqual(extract(r"\boxed 5$"), "5")

    def test_missing_answer_and_equivalence(self):
        self.assertFalse(correct(None, "5"))
        self.assertTrue(correct(r"\frac{1}{2}", "0.5"))
        self.assertFalse(correct("2", "3"))

    def test_extraction_matches_published_functions(self):
        # Load only the three pure extraction functions; the upstream module
        # otherwise imports an unpublished, unrelated loop-detection dependency.
        source = Path(__file__).resolve().parents[1] / "vendor/exp8_math/code/mathqa.py"
        tree = ast.parse(source.read_text())
        nodes = [n for n in tree.body if isinstance(n, ast.FunctionDef)
                 and n.name in {"answer_text", "last_boxed", "_box_at"}]
        self.assertEqual(len(nodes), 3)
        namespace = {}
        exec(compile(ast.Module(body=nodes, type_ignores=[]), str(source), "exec"), namespace)
        for text in (r"\boxed{1}</think>\boxed{2}", r"\boxed{\frac{1}{2}}", r"\boxed 5$",
                     r"\fbox{7}", r"\boxed{1} \boxed{2", r"\boxed{}", "no answer",
                     r"\boxed { 42 }", r"\boxed{1} then \fbox{2}"):
            expected = namespace["last_boxed"](namespace["answer_text"](text))
            self.assertEqual(extract(text), expected)


if __name__ == "__main__":
    unittest.main()
