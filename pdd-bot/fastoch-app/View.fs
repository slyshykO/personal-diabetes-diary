module View

open Browser.Types
open Feliz
open Feliz.Router

open State

let private isPlainLeftClick (e: MouseEvent) =
    e.button = 0.0 && not (e.altKey || e.ctrlKey || e.metaKey || e.shiftKey)

let private navLink currentRoute route (label: string) =
    let isActive = currentRoute = route

    Html.a
        [
            prop.href (pathFromRoute route)
            prop.classes [ "btn"; if isActive then "btn-primary" else "btn-ghost" ]
            prop.text label
            prop.onClick (fun e ->
                if isPlainLeftClick e then
                    e.preventDefault ()

                    if not isActive then
                        Router.navigatePath (pathFromRoute route))
        ]

let private counterView dispatch model =
    Html.div
        [
            prop.classes [ "space-y-4" ]
            prop.children
                [
                    Html.ul
                        [
                            Html.li
                                [
                                    prop.classes [ "text-lg"; "font-bold" ]
                                    prop.text $"{model.Counter}"
                                    if model.Counter = 0 then
                                        prop.style [ style.color "green" ]
                                    elif model.Counter >= 10 then
                                        prop.style [ style.color "red"; style.backgroundColor "lightblue" ]

                                    prop.onWheel (fun e -> dispatch (if e.deltaY > 0 then Incr else Decr))
                                ]
                        ]
                    Html.div
                        [
                            prop.classes [ "join" ]
                            prop.children
                                [
                                    Html.button
                                        [
                                            prop.classes [ "btn"; "btn-primary"; "join-item" ]
                                            prop.text "+"
                                            prop.onClick (fun _ -> dispatch Incr)
                                        ]
                                    Html.button
                                        [
                                            prop.classes [ "btn"; "btn-primary"; "join-item" ]
                                            prop.text "-"
                                            prop.onClick (fun _ -> dispatch Decr)
                                        ]
                                    Html.button
                                        [
                                            prop.classes [ "btn"; "btn-secondary"; "join-item" ]
                                            prop.text "Reset"
                                            prop.onClick (fun _ -> dispatch Reset)
                                        ]
                                ]
                        ]
                ]
        ]

let private homeView () =
    Html.div
        [
            prop.classes [ "space-y-4" ]
            prop.children
                [
                    Html.h1 [ prop.classes [ "text-2xl"; "font-bold" ]; prop.text "Diabetes diary" ]
                    Html.p
                        [
                            prop.classes [ "max-w-prose" ]
                            prop.text "Your diary dashboard will live here."
                        ]
                    Html.button
                        [
                            prop.classes [ "btn"; "btn-primary" ]
                            prop.text "Open counter"
                            prop.onClick (fun _ -> Router.navigatePath (pathFromRoute Counter))
                        ]
                ]
        ]

let private notFoundView parts =
    let path = pathFromRoute (NotFound parts)

    Html.div
        [
            prop.classes [ "space-y-4" ]
            prop.children
                [
                    Html.h1 [ prop.classes [ "text-2xl"; "font-bold" ]; prop.text "Page not found" ]
                    Html.p [ prop.classes [ "max-w-prose" ]; prop.text $"No route matches {path}." ]
                    Html.button
                        [
                            prop.classes [ "btn"; "btn-primary" ]
                            prop.text "Go home"
                            prop.onClick (fun _ -> Router.navigatePath (pathFromRoute Home))
                        ]
                ]
        ]

let private pageView dispatch model =
    match model.Route with
    | Home -> homeView ()
    | Counter -> counterView dispatch model
    | NotFound path -> notFoundView path

let private layout model dispatch =
    Html.div
        [
            prop.classes [ "min-h-screen"; "p-6"; "space-y-6" ]
            prop.children
                [
                    Html.nav
                        [
                            prop.classes [ "flex"; "gap-2" ]
                            prop.children [ navLink model.Route Home "Home"; navLink model.Route Counter "Counter" ]
                        ]
                    pageView dispatch model
                ]
        ]

let view model dispatch =
    React.router
        [
            router.pathMode
            router.onUrlChanged (UrlChanged >> dispatch)
            router.children (layout model dispatch)
        ]
