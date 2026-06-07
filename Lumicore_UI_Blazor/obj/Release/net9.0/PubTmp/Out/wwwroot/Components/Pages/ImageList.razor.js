
export function registerScroll(dotNetHelper) {

    let loading = false;

    window.addEventListener('scroll', async () => {

        if (loading)
            return;

        const scrollPosition =
            window.innerHeight + window.scrollY;

        const threshold =
            document.documentElement.scrollHeight - 300;

        if (scrollPosition >= threshold) {

            loading = true;

            await dotNetHelper.invokeMethodAsync(
                'LoadMoreFromJs');

            loading = false;
        }
    });
}

