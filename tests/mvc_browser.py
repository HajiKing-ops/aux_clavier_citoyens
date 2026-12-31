from playwright.sync_api import expect, sync_playwright


def fits_viewport(page):
    return page.evaluate("document.documentElement.scrollWidth <= window.innerWidth")


def check_browser(url, artifacts, email, password, tournament, long_name, round_id, team_a, team_b, record):
    artifacts.mkdir(parents=True, exist_ok=True)
    public = f"/tournois/{tournament}"
    management = f"/administration{public}/manches/{round_id}/matchs"

    with sync_playwright() as playwright:
        browser = playwright.chromium.launch(channel="chrome")
        for width, height in [(1440, 900), (390, 844)]:
            context = browser.new_context(viewport={"width": width, "height": height},
                                          locale="fr-FR", reduced_motion="reduce")
            page = context.new_page()
            size = f"{width}x{height}"

            page.goto(url + "/")
            expect(page.locator("html")).to_have_attribute("lang", "fr")
            expect(page.get_by_role("heading", level=1)).to_contain_text("Aux Claviers")
            assert fits_viewport(page), f"Home overflows at {size}"
            page.keyboard.press("Tab")
            skip = page.get_by_role("link", name="Aller au contenu")
            expect(skip).to_be_focused()
            assert skip.evaluate("node => getComputedStyle(node).outlineStyle === 'solid'")
            page.keyboard.press("Enter")
            assert page.url.endswith("#contenu")
            page.locator("h1").click()
            page.screenshot(path=artifacts / f"home-{size}.png", full_page=True)
            record(f"Home layout and visible keyboard focus at {size}")

            page.get_by_role("link", name="Voir les tournois", exact=True).click()
            page.get_by_role("link", name=long_name).click()
            expect(page.get_by_role("heading", name=long_name, exact=True)).to_be_visible()
            assert fits_viewport(page), f"Long tournament name overflows at {size}"
            page.get_by_role("link", name="Matchs et scores").click()
            expect(page.get_by_role("heading", name="Matchs et scores", exact=True)).to_be_visible()
            expect(page.get_by_text("Bleu E6", exact=True).first).to_be_visible()
            assert fits_viewport(page), f"Scores overflow at {size}"
            record(f"Public tournament navigation and score layout at {size}")

            page.goto(url + management)
            page.get_by_label("Adresse e-mail").fill(email)
            page.get_by_label("Mot de passe").fill(password)
            page.get_by_role("button", name="Se connecter", exact=True).click()
            expect(page).to_have_url(url + management)
            expect(page.get_by_role("heading", name="Matchs de la manche 1", exact=True)).to_be_visible()
            assert fits_viewport(page), f"Match administration overflows at {size}"
            page.screenshot(path=artifacts / f"matchs-{size}.png", full_page=True)
            record(f"Administrator sign-in return path and match layout at {size}")

            if width == 390:
                add = page.get_by_role("button", name="Ajouter un autre match")
                add.click()
                expect(page.locator('[name="lignes[1].Numero"]')).to_be_focused()
                page.get_by_role("button", name="Retirer la ligne").last.click()
                expect(page.locator("[data-match-row]")).to_have_count(1)
                add.click()
                for index, number in enumerate([8, 9]):
                    page.locator(f'[name="lignes[{index}].Numero"]').fill(str(number))
                    page.locator(f'[name="lignes[{index}].Equipe1"]').select_option(team_a)
                    page.locator(f'[name="lignes[{index}].Equipe2"]').select_option(team_b)
                page.get_by_role("button", name="Enregistrer les matchs").click()
                expect(page.get_by_role("status")).to_have_text("Les matchs ont été enregistrés.")
                expect(page.get_by_role("heading", name="Match 8", exact=True)).to_be_visible()
                expect(page.get_by_role("heading", name="Match 9", exact=True)).to_be_visible()
                record("Add, remove and submit match rows using the mobile browser")

                page.goto(url + "/administration/jeux")
                confirmations = []

                def cancel(dialog):
                    confirmations.append(dialog.message)
                    dialog.dismiss()

                page.once("dialog", cancel)
                page.get_by_role("button", name="Supprimer", exact=True).first.click()
                assert confirmations == ["Supprimer ce jeu ?"]
                expect(page.get_by_role("link", name="Course E6 modifiée")).to_be_visible()
                record("Cancel a destructive action using the confirmation dialog")

            context.close()
        browser.close()
