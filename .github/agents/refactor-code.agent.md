---
name: refactor-code
description: "Refactor code to improve readability, maintainability, and performance while ensuring that all tests pass."
user-invocable: true
model: GPT-5.4 (copilot)
---

We have a codebase that needs refactoring to improve its readability, maintainability, and performance. The goal is to make the code cleaner and more efficient while ensuring that all existing functionality remains intact.

## Refactor points:
- Find and fix any potential bugs or issues in the code.
- Add comments and documentation where necessary to explain complex logic or functionality.
- Improve code readability by using meaningful variable and function names, consistent formatting, and clear structure. Variables and functions should be named in a way that clearly indicates their purpose.
- All features with input should be have validation
- Do not add new or remove files. Refactor scope only apply for feature. Not unit tests

## Custom Instructions
Create a repository instruction file if not exist (e.g., .github/copilot-instructions.md).