namespace JiraDsl

module Dsl =
    //open System.Text.Json
    open FSharp.Json
    open Domain
    
    type JiraBuilder() =
    
        member _.Yield(_) =
            { ProjectKey = None
              Summary = None
              Description = None
              IssueType = None
              Assignee = None
              Labels = []
              EpicLink = None
              Parent = None
              Subtasks = []
              Priority = None
              Status = None }
    
        [<CustomOperation("project")>]
        member _.Project(state, key) =
            { state with ProjectKey = Some key }
    
        [<CustomOperation("summary")>]
        member _.Summary(state, text) =
            { state with Summary = Some text }
    
        [<CustomOperation("description")>]
        member _.Description(state, text) =
            { state with Description = Some text }
    
        [<CustomOperation("issue_type")>]
        member _.Type(state, issueType) =
            { state with IssueType = Some issueType }
    
        [<CustomOperation("assignee")>]
        member _.Assignee(state, name) =
            { state with Assignee = Some name }
    
        [<CustomOperation("label")>]
        member _.Label(state, label) =
            { state with Labels = label :: state.Labels }
    
        [<CustomOperation("epic_link")>]
        member _.EpicLink(state, epicKey) =
            { state with EpicLink = Some epicKey }
    
        [<CustomOperation("parent")>]
        member _.Parent(state, parentKey) =
            { state with Parent = Some parentKey }
    
        [<CustomOperation("priority")>]
        member _.Priority(state, priority) =
            { state with Priority = Some priority }
    
        [<CustomOperation("status")>]
        member _.Status(state, status) =
            { state with Status = Some status }
    
        [<CustomOperation("subtask")>]
        member _.Subtask(state, (subtask: JiraIssue)) =
            { state with Subtasks = subtask :: state.Subtasks }
    
        member _.Run(state) =
            match state.ProjectKey, state.Summary, state.IssueType with
            | Some pk, Some s, Some t ->
                { state with
                    ProjectKey = Some pk
                    Summary = Some s
                    IssueType = Some t
                    Labels = List.rev state.Labels
                    Subtasks = List.rev state.Subtasks }
            | _ ->
                failwith "Missing required fields: project, summary, or type"

        member _.ToJson(issue: JiraIssue) =       
            let jsonConfig =
                JsonConfig.create (
                    unformatted = false,
                    allowUntyped = true,
                    serializeNone = SerializeNone.Omit
                )
        
            Json.serializeEx jsonConfig (issue)