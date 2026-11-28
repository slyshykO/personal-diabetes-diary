module State

open Elmish
open Feliz.Router

type Route =
    | Home
    | Counter
    | NotFound of string list

let routeFromPathParts parts =
    match parts with
    | [] -> Home
    | [ "counter" ] -> Counter
    | _ -> NotFound parts

let pathFromRoute route =
    match route with
    | Home -> "/"
    | Counter -> "/counter"
    | NotFound parts -> Router.formatPath parts

type Model = { Counter: int; Route: Route }

type Action =
    | Incr
    | Decr
    | Reset
    | UrlChanged of string list

let init () =
    {
        Counter = 0
        Route = Router.currentPath () |> routeFromPathParts
    },
    Cmd.none

let update cmd model =
    match cmd with
    | Incr ->
        { model with
            Counter = model.Counter + 1
        },
        Cmd.none
    | Decr ->
        { model with
            Counter = model.Counter - 1 |> max 0
        },
        Cmd.none
    | Reset -> { model with Counter = 0 }, Cmd.none
    | UrlChanged parts ->
        printf "URL changed: %A" parts

        { model with
            Route = routeFromPathParts parts
        },
        Cmd.none
