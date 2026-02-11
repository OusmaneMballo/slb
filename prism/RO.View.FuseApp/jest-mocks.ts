/* eslint-disable @typescript-eslint/no-empty-function */
class MockResizeObserver {
    public observe() {}
    public unobserve() {}
    public disconnect() {}
}

window.ResizeObserver = MockResizeObserver;