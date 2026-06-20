import os

import requests
import streamlit as st

API_URL = os.getenv("API_URL", "http://localhost:5000")

EXAMPLE_QUESTIONS = [
    "What modules are impacted if DiscountService changes?",
    "Which ticket introduced discount eligibility?",
    "Explain discount architecture.",
    "Generate regression test cases.",
    "Which React components consume OrderController?",
]

st.set_page_config(
    page_title="AI Impact Analysis Assistant",
    page_icon="🔍",
    layout="wide",
)

st.title("AI Impact Analysis Assistant")
st.caption("RAG-powered impact analysis across tickets, docs, code, and schema.")

if "messages" not in st.session_state:
    st.session_state.messages = []

with st.sidebar:
    st.header("Example Questions")
    for question in EXAMPLE_QUESTIONS:
        if st.button(question, use_container_width=True):
            st.session_state.pending_question = question

    st.divider()
    st.markdown("**API:** `{url}`".format(url=API_URL))

for message in st.session_state.messages:
    with st.chat_message(message["role"]):
        st.markdown(message["content"])

prompt = st.chat_input("Ask about impact, architecture, tickets, or tests...")

if "pending_question" in st.session_state:
    prompt = st.session_state.pop("pending_question")

if prompt:
    st.session_state.messages.append({"role": "user", "content": prompt})
    with st.chat_message("user"):
        st.markdown(prompt)

    with st.chat_message("assistant"):
        with st.spinner("Analyzing impact..."):
            try:
                response = requests.post(
                    f"{API_URL}/api/chat",
                    json={"question": prompt},
                    timeout=300,
                )
                response.raise_for_status()
                answer = response.json().get("answer", "No answer returned.")
            except requests.RequestException as exc:
                answer = f"Error contacting API: {exc}"

        st.markdown(answer)
        st.session_state.messages.append({"role": "assistant", "content": answer})
