---
applyTo: '**'
---

# Agent communication protocol

## Workflow states

- PLANNING
- AWAITING_APPROVAL
- IMPLEMENTING
- REVIEWING
- CHANGES_REQUIRED
- COMPLETED
- BLOCKED

## Planning output

The planner must provide:

- Task identifier
- Objective
- Acceptance criteria
- Affected files
- Implementation steps
- Required tests
- Identified risks
- Status

## Implementation output

The implementer must provide:

- Task identifier
- Modified files
- Implemented requirements
- Build result
- Test result
- Deviations from plan
- Status

## Review output

The reviewer must provide:

- Task identifier
- Findings
- Severity of each finding
- Unfulfilled acceptance criteria
- Required corrections
- Final verdict

## Workflow constraints

- Do not implement unapproved plans.
- Do not silently change acceptance criteria.
- Do not report unexecuted tests as passing.
- Escalate unresolved ambiguity to the human.
- Allow a maximum of three revision cycles.
- Escalate if the revision limit is reached.