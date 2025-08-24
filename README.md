**🚀 Please run `\tools\hooks\install-hooks.bat` after cloning the project, before you start development for the first time**

### 1. **Branch Naming Strategy**

Branches should be named to reflect the task and module they pertain to. Use the following format:

```markdown
[ModuleName]/[SubModule]/[type]/[short-description]
```

- **`ModuleName`**: Specifies the module impacted by the changes (e.g., `Forwarding`, `Vendor`, `ControlTower`).
- **`SubModuleName`**: Specifies the sub-module impacted by the changes (e.g., `Shipment`, `Booking`, `ShippingInstruction`).
- **`type`**: The purpose of the branch:
  - `feat`: For new features.
  - `fix`: For bug fixes.
  - `chore`: For maintenance tasks like updating dependencies or configurations.
  - `hotfix`: For urgent fixes on production.
- **`short-description`**: A concise summary of the task or feature.

Examples:

- Forwarding/Shipment/chore/shipment-milestone-aggregation-update
- Vendor/Booking/feat/save-as-draft

### 2. **Commit Message Format**

When working with **Cargowise Module**, it's important to use clear and consistent commit messages. Adopting the **Conventional Commit** format will help you maintain clarity, especially when you're dealing with multiple module in the same repository.

Here’s the format for your commit messages:

```markdown
[ModuleName] <type>: <message>
```

- **`type`**: Describes the purpose of the change (e.g., `feat`, `fix`, `chore`, `docs`, etc.).
- **`message`**: A concise description of the change.

### 3. **Commit Examples**

```markdown
feat: implement new shipment tracking API integration
```

### 4. **PR Title Format**

PR titles can follow the same pattern:

- **Feature PR in Forwarding Module**:

```markdown
[Forwarding] feat: implement milestone for shipment, consol, and container
```

- **Bug Fix PR in Vendor**:

```markdown
[Vendor] fix: resolve email template issue
```

- **Chore PR in CMS**:

```markdown
[CMS] chore: update logic on aggregation
```

### 5. **PR Description**

Your PR descriptions should include the following:

```markdown
### Summary of changes

- [Briefly describe what was changed and why]

### Library Introduced (if any)

- [List new libraries/packages added and their purpose]

### How to Test (if any)

- [Explain steps to test the changes, if applicable]

### Additional Notes (if any)

- [Mention any known issues, pending tasks, or related discussions]
```

### 6. **Squashing Commits**

When merging the PR, it’s best to **squash** all the commits into one to keep your git history clean. This will combine all changes from the PR into a single commit while maintaining your commit message format.

### 7. **PR Reviews**

When requesting a PR review:

- Clearly explain the change’s scope, especially if it affects multiple module.
- Be concise in your description but provide enough context for reviewers to understand the changes in **Cargowise Integration**, **Cargowise Module**.

NOTE: IF THERE IS NEW ADDITIONAL LIBRARY INCLUDED TO THE PROJECT. IT IS IMPORTANT TO WRITE THE DETAIL ABOUT THE LIBRARY AND THE REASON WHY IT IS REQUIRED
