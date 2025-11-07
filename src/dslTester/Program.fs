open JiraDsl.Domain
open JiraDsl.Dsl

let jira = JiraBuilder()

let task =
    jira {
        project "GAMEDEV"
        summary "Refactor AI pathfinding"
        description "Improve movement precision and performance."
        issue_type JiraIssueType.Task
        assignee "jane.doe"
        label "ai"
        label "pathfinding"
        priority High
        status InProgress

        subtask (
            jira {
                project "GAMEDEV"
                summary "Add unit tests for pathfinding"
                description "Verify path calculations and movement bounds."
                issue_type JiraIssueType.Subtask
                assignee "qa.engineer"
                priority Medium
                status Todo
            }
        )

        subtask (
            jira {
                project "GAMEDEV"
                summary "Optimize A* algorithm"
                description "Reduce node allocations and cache paths."
                issue_type JiraIssueType.Subtask
                assignee "john.doe"
                priority High
                status InProgress
            }
        )
    }

printfn "%A" task

printfn "%s" (jira.ToJson task)
