---
applyTo: "**"
---

# Evaluation policy

## Mandatory checks

- Compilation succeeds.
- All required automated tests pass.
- Existing functionality remains intact.
- Acceptance criteria have verification evidence.
- No unauthorized changes to validation infrastructure.

## Qualitative checks

- Maintainability
- Readability
- Architectural consistency
- Security
- Performance
- Scope adherence

## Evidence requirements

Every evaluation result must reference at least one:

- Command output
- Test result
- Source file and line
- Acceptance criterion
- CI artifact

## Verdict rules

PASS:
All mandatory checks passed.

FAIL:
At least one mandatory check failed.

INCONCLUSIVE:
Required evidence is unavailable and no mandatory
check has already failed.

## Prohibited behavior

- Weakening tests to obtain a passing result.
- Removing failing tests.
- Suppressing errors without justification.
- Changing evaluation thresholds during execution.
- Fabricating execution results.