module Main

open Elmish
open Elmish.React
open Elmish.HMR

open State
open View

Program.mkProgram init update view
|> Program.withReactSynchronous "app"
|> Program.run
