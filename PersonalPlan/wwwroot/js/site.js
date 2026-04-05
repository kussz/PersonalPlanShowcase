window.downloadFileFromStream = async (fileName, contentStreamReference) => {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
}

window.toggleBodyScroll = (isModalOpen) => {
    if (isModalOpen) {
        document.body.classList.add('modal-open');
        document.body.style.paddingRight = (window.innerWidth - document.documentElement.clientWidth) + 'px';
    } else {
        document.body.classList.remove('modal-open');
        document.body.style.paddingRight = '0px';
    }
};