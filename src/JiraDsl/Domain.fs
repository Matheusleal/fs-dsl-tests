namespace JiraDsl

module Domain =

    type JiraIssueType =
        | Epic
        | Story
        | Task
        | Subtask
        | Bug
    
    type JiraPriority =
        | Highest
        | High
        | Medium
        | Low
        | Lowest
    
    type JiraStatus =
        | Todo
        | InProgress
        | Done
        | Blocked
    
    type JiraIssue = {
        ProjectKey: string option
        Summary: string option
        Description: string option
        IssueType: JiraIssueType option
        Assignee: string option
        Labels: string list
        EpicLink: string option
        Parent: string option
        Subtasks: JiraIssue list
        Priority: JiraPriority option
        Status: JiraStatus option
    }
